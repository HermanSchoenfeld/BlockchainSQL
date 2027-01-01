// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

// The web explorer's controls: the grid, its column chooser, the popup and the forms that are sent without leaving the page.
// The server writes an element with the options (DataGrid, RemotePopup and AjaxFormScope in Code) and this script does the rest.
(function ($) {
	'use strict';

	// Creates an element with a class and, optionally, children
	function create(tag, className, ...children) {
		const element = document.createElement(tag);
		if (className)
			element.className = className;
		element.append(...children);
		return element;
	}

	function createButton(className, ...children) {
		const button = create('button', className, ...children);
		button.type = 'button';
		return button;
	}

	// Two dots that circle each other over a dimmed area
	function createBusyOverlay() {
		return create('div', 'bs-busy', create('div', 'bs-busy-dots', create('i'), create('i')));
	}

	// Posts form fields and returns the response. Every status but success is an error.
	async function post(url, fields) {
		const response = await fetch(url, { method: 'POST', body: fields, headers: { 'X-Requested-With': 'XMLHttpRequest' } });
		if (!response.ok)
			throw new Error(`The server answered ${response.status}`);
		return response;
	}


	// ---------------------------------------------------------------- Column chooser

	// The list that shows and hides a grid's columns. One is open at a time.
	class ColumnChooser {
		static searchFrom = 10; // a list longer than this can be searched
		static maxHeight = 420;

		constructor(grid, button) {
			this.grid = grid;
			this.button = button;
			this.focused = 0;
			button.addEventListener('click', () => this.element ? this.close() : this.open());
		}

		open() {
			this.list = create('ul');
			this.list.addEventListener('click', event => this.toggleItem(event.target.closest('li')));
			this.list.addEventListener('mousemove', event => this.focusItem(event.target.closest('li')));
			this.element = create('div', 'bs-chooser', this.list);
			if (this.grid.columns.length > ColumnChooser.searchFrom) {
				this.search = create('input', 'bs-chooser-search');
				this.search.type = 'text';
				this.search.placeholder = 'search...';
				this.search.setAttribute('aria-label', 'Search columns');
				this.search.addEventListener('input', () => { this.focused = 0; this.renderItems(); });
				this.element.prepend(create('div', 'bs-chooser-head', this.search));
			}
			this.focused = 0;
			this.renderItems();
			document.body.append(this.element);
			this.button.classList.add('bs-open');
			this.button.setAttribute('aria-expanded', 'true');

			// The height stays what it is now while a search shortens the list
			this.element.style.height = `${Math.min(this.element.offsetHeight, ColumnChooser.maxHeight)}px`;
			this.place();
			(this.search || this.button).focus({ preventScroll: true });

			this.onPointerDown = event => {
				if (!this.element.contains(event.target) && !this.button.contains(event.target))
					this.close();
			};
			this.onKeyDown = event => this.handleKey(event);
			document.addEventListener('pointerdown', this.onPointerDown);
			document.addEventListener('keydown', this.onKeyDown, true);
		}

		close() {
			document.removeEventListener('pointerdown', this.onPointerDown);
			document.removeEventListener('keydown', this.onKeyDown, true);
			this.element.remove();
			this.element = this.search = null;
			this.button.classList.remove('bs-open');
			this.button.setAttribute('aria-expanded', 'false');
		}

		// Below the button when it fits there, otherwise above it, with the right edges aligned
		place() {
			const anchor = this.button.getBoundingClientRect();
			const width = this.element.offsetWidth, height = this.element.offsetHeight;
			const view = document.documentElement;
			const below = view.clientHeight - anchor.bottom, above = anchor.top;
			const top = below >= height || below >= above ? anchor.bottom : Math.max(anchor.top - height, 0);
			this.element.style.left = `${Math.max(Math.min(anchor.right, view.clientWidth) - width, 0) + window.scrollX}px`;
			this.element.style.top = `${top + window.scrollY}px`;
		}

		renderItems() {
			const text = this.search ? this.search.value.trim().toLowerCase() : '';
			const shown = this.grid.columns.filter(column => column.title.toLowerCase().includes(text));
			this.list.replaceChildren(...shown.map((column, index) => {
				const item = create('li', (column.hidden ? '' : 'bs-ticked') + (index === this.focused ? ' bs-focused' : ''), column.title || '\u00a0');
				item.column = column;
				return item;
			}));
		}

		focusItem(item) {
			if (!item || item.classList.contains('bs-focused'))
				return;
			this.list.querySelector('.bs-focused')?.classList.remove('bs-focused');
			item.classList.add('bs-focused');
			this.focused = [...this.list.children].indexOf(item);
		}

		toggleItem(item) {
			if (!item)
				return;
			this.grid.toggleColumn(item.column);
			if (this.search && this.search.value) {
				this.search.value = '';
				this.focused = 0;
			}
			this.renderItems();
			this.place();
		}

		handleKey(event) {
			const items = [...this.list.children];
			const current = this.list.querySelector('.bs-focused');
			switch (event.key) {
				case 'Escape':
					this.close();
					this.button.focus();
					break;
				case 'Enter':
					this.toggleItem(current);
					break;
				case 'ArrowDown':
				case 'ArrowUp':
					const next = items[items.indexOf(current) + (event.key === 'ArrowDown' ? 1 : -1)];
					this.focusItem(next);
					next?.scrollIntoView({ block: 'nearest' });
					break;
				case 'Tab':
					this.close();
					return;
				default:
					return;
			}
			event.preventDefault();
			event.stopPropagation();
		}
	}


	// ---------------------------------------------------------------- Grid

	class DataGrid {
		static handleWidth = 10;
		static narrowScreen = 1000; // below this width a long list of pages becomes arrows

		constructor(element) {
			this.element = element;
			this.options = JSON.parse(element.dataset.grid);
			this.columns = this.options.columns.map((column, index) => ({
				...column,
				index,
				title: column.header ?? column.name,
				field: column.name.charAt(0).toLowerCase() + column.name.slice(1),
				minWidth: column.minWidth ?? column.width
			}));
			this.page = 1;
			this.sort = []; // { name, direction }, the most significant first
			this.rows = [];
			this.pageCount = null;
			this.details = new Map(); // key of a row -> its panel
			this.requests = 0;
			this.storageKey = `bsql.grid.${element.id}`;
			this.restore();
			this.build();
			this.renderHeader();
			this.load();
		}

		get visibleColumns() {
			return this.columns.filter(column => !column.hidden);
		}

		// ---- What the browser remembers until it is closed

		restore() {
			if (!this.options.remember)
				return;
			try {
				const saved = JSON.parse(sessionStorage.getItem(this.storageKey));
				if (!saved)
					return;
				this.page = saved.page;
				this.sort = saved.sort.filter(sort => this.columns.some(column => column.sortable && column.name === sort.name));
				for (const column of this.columns)
					Object.assign(column, saved.columns[column.name]);
			} catch {
				// Storage that is switched off or holds something else leaves the grid as the page declares it
			}
		}

		save() {
			if (!this.options.remember)
				return;
			const columns = Object.fromEntries(this.columns.map(column => [column.name, { width: column.width, hidden: column.hidden }]));
			try {
				sessionStorage.setItem(this.storageKey, JSON.stringify({ page: this.page, sort: this.sort, columns }));
			} catch {
				// The grid works without storage, it only forgets
			}
		}

		// ---- Structure

		build() {
			this.headerRow = create('tr');
			this.headerColumns = create('colgroup');
			this.headerInner = create('div', 'bs-grid-inner', create('table', null, this.headerColumns, create('tbody', null, this.headerRow)));
			this.header = create('div', 'bs-grid-header', this.headerInner);

			this.body = create('tbody');
			this.bodyColumns = create('colgroup');
			this.bodyInner = create('div', 'bs-grid-inner', create('table', null, this.bodyColumns, this.body));
			this.scroller = create('div', 'bs-grid-scroller', this.bodyInner);
			this.content = create('div', 'bs-grid-content', this.scroller);

			const reload = createButton('bs-button bs-reload', create('span', 'bs-reload-icon'));
			reload.setAttribute('aria-label', 'Reload');
			reload.addEventListener('click', () => this.load());
			this.pager = create('div', 'bs-pager');
			const choose = createButton('bs-button bs-choose', create('i'), create('i'), create('i'));
			choose.setAttribute('aria-label', 'Choose columns');
			choose.setAttribute('aria-expanded', 'false');
			this.footer = create('div', 'bs-grid-footer', choose, create('div', 'bs-reload-box', reload, create('span', 'bs-busy-bars')), this.pager);

			this.element.replaceChildren(this.header, this.content, this.footer);
			this.chooser = new ColumnChooser(this, choose);

			this.scroller.addEventListener('scroll', () => this.header.scrollLeft = this.scroller.scrollLeft);
			this.headerRow.addEventListener('click', event => this.sortBy(event.target.closest('td')?.column));
			this.pager.addEventListener('click', event => this.goTo(event.target.closest('button')?.page));
			this.body.addEventListener('click', event => this.handleRowClick(event));
			window.addEventListener('resize', () => { this.placeHandles(); this.renderPager(); });
		}

		// ---- Columns

		renderHeader() {
			const columns = this.visibleColumns;
			this.headerRow.replaceChildren(...columns.map(column => {
				const cell = create('td', null, create('div', 'bs-grid-title', column.title));
				cell.column = column;
				if (column.sortable) {
					const sort = this.sort.find(sort => sort.name === column.name);
					cell.className = 'bs-sortable' + (sort ? ` bs-${sort.direction}` : '');
					cell.firstChild.append(create('i', 'bs-sort-icon'));
				}
				return cell;
			}));
			this.headerInner.querySelectorAll('.bs-handle').forEach(handle => handle.remove());
			this.handles = columns.filter(column => column.resizable).map(column => {
				const handle = create('div', 'bs-handle');
				handle.column = column;
				handle.addEventListener('pointerdown', event => this.startResize(event, handle));
				this.headerInner.append(handle);
				return handle;
			});
			this.applyWidths();
		}

		// The browser shares the room that is left in proportion to the widths. Without room the grid scrolls sideways.
		applyWidths() {
			const columns = this.visibleColumns;
			for (const group of [this.headerColumns, this.bodyColumns])
				group.replaceChildren(...columns.map(column => {
					const element = create('col');
					element.style.width = `${column.width}px`;
					return element;
				}));
			const total = columns.reduce((sum, column) => sum + column.width, 0);
			this.headerInner.style.minWidth = this.bodyInner.style.minWidth = `${total}px`;
			this.placeHandles();
			this.header.scrollLeft = this.scroller.scrollLeft;
		}

		placeHandles() {
			const origin = this.headerInner.getBoundingClientRect();
			const cells = [...this.headerRow.cells];
			for (const handle of this.handles) {
				const right = cells.find(cell => cell.column === handle.column).getBoundingClientRect().right - origin.left;
				handle.style.left = `${Math.min(right - DataGrid.handleWidth / 2, origin.width - DataGrid.handleWidth)}px`;
			}
		}

		startResize(event, handle) {
			event.preventDefault();
			const columns = this.visibleColumns;
			const shown = new Map(columns.map((column, index) => [column, this.headerRow.cells[index].getBoundingClientRect().width]));
			const from = event.clientX;
			const move = event => this.resizeColumn(handle.column, event.clientX - from, shown);
			const end = () => {
				handle.removeEventListener('pointermove', move);
				handle.removeEventListener('lostpointercapture', end);
				this.save();
			};
			handle.setPointerCapture(event.pointerId);
			handle.addEventListener('pointermove', move);
			handle.addEventListener('lostpointercapture', end);
		}

		// The dragged column follows the pointer. The others share what is left of the grid, but none gets narrower than its minimum.
		resizeColumn(column, distance, shown) {
			const columns = this.visibleColumns;
			const others = columns.filter(other => other !== column);
			const width = Math.max(shown.get(column) + distance, column.minWidth);
			const room = this.header.clientWidth - width;
			const sum = others.reduce((total, other) => total + shown.get(other), 0);
			const smallest = Math.max(0, ...others.map(other => other.minWidth / shown.get(other)));
			const overflowed = sum + shown.get(column) > this.header.clientWidth + 1;
			let share = sum > 0 ? room / sum : 1;
			if (share < 1)
				share = overflowed ? 1 : Math.min(1, Math.max(share, smallest));
			column.width = width;
			for (const other of others)
				other.width = shown.get(other) * share;

			// Remembered as small as the minimums allow, so that the columns keep their proportions in a smaller window too
			if (columns.reduce((total, each) => total + each.width, 0) <= this.header.clientWidth + 1) {
				const scale = Math.min(1, Math.max(...columns.map(each => each.minWidth / each.width)));
				for (const each of columns)
					each.width *= scale;
			}
			this.applyWidths();
		}

		toggleColumn(column) {
			column.hidden = !column.hidden;
			this.save();
			this.renderHeader();
			this.renderRows();
		}

		// ---- Order and pages

		// Each click takes the next of: ascending, descending, unsorted
		sortBy(column) {
			if (!column?.sortable)
				return;
			const current = this.sort.find(sort => sort.name === column.name);
			const direction = !current ? 'asc' : current.direction === 'asc' ? 'desc' : null;
			if (!this.options.multipleSort)
				this.sort = direction ? [{ name: column.name, direction }] : [];
			else if (!current)
				this.sort.push({ name: column.name, direction });
			else if (direction)
				current.direction = direction;
			else
				this.sort = this.sort.filter(sort => sort !== current);
			this.renderHeader();
			this.load();
		}

		goTo(page) {
			if (page)
				this.load(page);
		}

		renderPager() {
			const count = this.pageCount ?? 0, page = this.page;
			const narrow = document.documentElement.clientWidth < DataGrid.narrowScreen;
			const button = (target, content, className) => {
				const element = createButton(`bs-button ${className ?? ''}`, content);
				element.page = target;
				if (target === page) {
					element.classList.add('bs-selected');
					element.setAttribute('aria-current', 'page');
				}
				return element;
			};
			const hadFocus = this.pager.contains(document.activeElement);

			if (narrow && count > 5) {
				// First, previous, this page, next, last
				const arrow = (target, className, label, enabled) => {
					const element = button(target, create('span', `bs-arrow ${className}`));
					element.classList.remove('bs-selected');
					element.removeAttribute('aria-current');
					element.setAttribute('aria-label', label);
					element.disabled = !enabled;
					return element;
				};
				this.pager.replaceChildren(
					arrow(1, 'bs-left bs-double', 'First page', page > 1),
					arrow(page - 1, 'bs-left', 'Previous page', page > 1),
					button(page, String(page)),
					arrow(page + 1, 'bs-right', 'Next page', page < count),
					arrow(count, 'bs-right bs-double', 'Last page', page < count));
			} else {
				// The first and last page always, and between them the pages around this one
				const first = page <= 4 ? 1 : Math.min(page - 1, count - 3);
				const last = page <= 4 ? 5 : page + 1;
				const parts = [];
				let previous = 0;
				for (let number = 1; number <= count; number++) {
					if (count > 7 && number !== 1 && number !== count && (number < first || number > last))
						continue;
					if (number > previous + 1)
						parts.push(create('span', 'bs-gap', ' ... '));
					parts.push(button(number, String(number)));
					previous = number;
				}
				this.pager.replaceChildren(...parts);
			}
			if (hadFocus)
				this.pager.querySelector('.bs-selected')?.focus({ preventScroll: true });
		}

		// ---- Rows

		async load(page = this.page) {
			const request = ++this.requests;
			const fields = new URLSearchParams({ page, pageSize: this.options.pageSize });
			for (const sort of this.sort) {
				fields.append('sortNames', sort.name);
				fields.append('sortDirections', sort.direction);
			}
			this.showBusy(true);
			this.showError(null);
			try {
				const result = await (await post(this.options.url, fields)).json();
				if (request !== this.requests)
					return; // a later request replaced this one
				this.page = result.page;
				this.pageCount = result.pageCount;
				this.rows = result.rows;
				this.selected = null;
				const keys = new Set(this.rows.map(row => row.key));
				for (const key of this.details.keys())
					if (!keys.has(key))
						this.details.delete(key);
				this.renderRows();
				this.renderPager();
				this.save();
			} catch (error) {
				if (request !== this.requests)
					return;
				console.error(error);
				this.showError('The rows could not be loaded. Reload to try again.');
			}
			this.showBusy(false);
		}

		showBusy(busy) {
			this.element.classList.toggle('bs-loading', busy);
			this.overlay?.remove();
			this.overlay = busy ? createBusyOverlay() : null;
			if (busy)
				this.content.append(this.overlay);
		}

		showError(message) {
			this.error?.remove();
			this.error = message ? create('div', 'alert alert-danger no-margin', message) : null;
			if (message)
				this.content.append(this.error);
		}

		renderRows() {
			const columns = this.visibleColumns;
			const elements = [];
			this.rows.forEach((row, index) => {
				const element = create('tr', 'bs-row' + (index % 2 ? ' bs-alternate' : '') + (this.options.selectable ? ' bs-selectable' : '') + (row === this.selected ? ' bs-selected' : ''));
				element.row = row;
				for (const column of columns)
					element.append(this.createCell(column, row.item));
				elements.push(element);
				const detail = this.details.get(row.key);
				if (detail) {
					detail.firstChild.colSpan = columns.length;
					elements.push(detail);
				}
			});
			this.body.replaceChildren(...elements);
		}

		// The server prepares every value, and some of them are markup, such as the link to an outpoint
		createCell(column, item) {
			const cell = create('td');
			cell.innerHTML = column.html ?? (column.formatFunction ? window[column.formatFunction](item) : item[column.field]) ?? '';
			return cell;
		}

		handleRowClick(event) {
			const element = event.target.closest('tr');
			const row = element?.row;
			if (!row || element.parentElement !== this.body)
				return;
			if (this.options.detail && event.target.closest(`.${this.options.detail.buttonClass}`))
				this.toggleDetail(element, row);
			else if (this.options.selectable)
				this.select(row);
		}

		// A second click takes the selection back, which raises no event
		select(row) {
			this.selected = this.selected === row ? null : row;
			for (const element of this.body.rows)
				element.classList.toggle('bs-selected', element.row !== undefined && element.row === this.selected);
			if (this.selected)
				$(this.element).trigger('rowselected', [row.item]);
		}

		// The panel is loaded once. Closing only hides it.
		async toggleDetail(element, row) {
			const existing = this.details.get(row.key);
			if (existing) {
				existing.hidden = !existing.hidden;
				return;
			}
			const cell = create('td', 'bs-detail', create('div', 'bs-detail-wait', createBusyOverlay()));
			cell.colSpan = this.visibleColumns.length;
			const detail = create('tr', null, cell);
			this.details.set(row.key, detail);
			element.after(detail);
			try {
				cell.innerHTML = await (await post(this.options.detail.url, new URLSearchParams({ key: row.key }))).text();
			} catch (error) {
				console.error(error);
				this.details.delete(row.key);
				detail.remove();
				this.showError('The details could not be loaded. Try again.');
			}
		}
	}


	// ---------------------------------------------------------------- Popup

	// A window inside the page. It stays open until its cross is clicked and loads its content each time it opens.
	class Popup {
		static margin = 10;
		static lift = 45; // it sits this much above the middle of the screen
		static current = new Map(); // id -> the open window

		static async open(id) {
			Popup.current.get(id)?.close();
			const popup = new Popup(document.getElementById(id));
			Popup.current.set(id, popup);
			await popup.load();
		}

		constructor(source) {
			this.id = source.id;
			this.options = source.dataset;
			const title = create('div', 'bs-popup-title', this.options.popupTitle);
			title.id = `${this.id}-title`;
			const cross = createButton('bs-popup-close', '\u00d7');
			cross.setAttribute('aria-label', 'Close');
			cross.addEventListener('click', () => this.close());
			this.content = create('div', 'bs-popup-content');
			this.element = create('div', 'bs-popup', create('div', 'bs-popup-header', title, cross), this.content);
			this.element.setAttribute('role', 'dialog');
			this.element.setAttribute('aria-labelledby', title.id);
			document.body.append(this.element);
			this.place = this.place.bind(this);
			window.addEventListener('resize', this.place);
			this.place();
		}

		place() {
			const view = document.documentElement;
			const width = Math.min(Number(this.options.popupWidth), view.clientWidth - 2 * Popup.margin);
			const height = Math.min(Number(this.options.popupHeight), view.clientHeight - 2 * Popup.margin);
			this.element.style.width = `${width}px`;
			this.element.style.height = `${height}px`;
			this.element.style.left = `${(view.clientWidth - width) / 2}px`;
			this.element.style.top = `${Math.max((view.clientHeight - height) / 2 - Popup.lift, Popup.margin)}px`;
		}

		async load() {
			this.content.append(createBusyOverlay());
			try {
				const response = await fetch(this.options.popupUrl, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
				if (!response.ok)
					throw new Error(`The server answered ${response.status}`);
				this.content.innerHTML = await response.text();
			} catch (error) {
				console.error(error);
				this.content.replaceChildren(create('div', 'alert alert-danger', 'The content could not be loaded. Close this window and try again.'));
			}
		}

		close() {
			window.removeEventListener('resize', this.place);
			this.element.remove();
			Popup.current.delete(this.id);
		}
	}


	// ---------------------------------------------------------------- Forms

	// Sends a form of AjaxFormScope. The answer is either a result object for the form's own function, or the form's content with its
	// validation messages.
	async function submitForm(form) {
		const fields = new URLSearchParams(new FormData(form));
		window[form.dataset.beforeSubmit]?.(form);
		try {
			const response = await post(form.action, fields);
			if (response.headers.get('Content-Type')?.includes('application/json'))
				window[form.dataset.success]?.(await response.json());
			else
				fillForm(form, await response.text());
		} catch (error) {
			console.error(error);
			window[form.dataset.success]?.({ result: false, message: 'The form could not be sent. Reload the page and try again.' });
		}
	}

	// The form's request token is not part of the answer, so it is kept for the next attempt
	function fillForm(form, html) {
		const token = form.querySelector('input[name="__RequestVerificationToken"]');
		form.innerHTML = html;
		if (token && !form.querySelector('input[name="__RequestVerificationToken"]'))
			form.append(token);
	}


	document.addEventListener('submit', event => {
		if (!event.target.matches('form[data-ajax-form]'))
			return;
		event.preventDefault();
		submitForm(event.target);
	});

	document.addEventListener('click', event => {
		const opener = event.target.closest('[data-popup-open]');
		if (opener)
			Popup.open(opener.dataset.popupOpen);
	});

	$(() => document.querySelectorAll('[data-grid]').forEach(element => new DataGrid(element)));
})(jQuery);
