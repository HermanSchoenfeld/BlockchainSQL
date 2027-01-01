// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework.Web.AspNetCore.MVC;

namespace BlockchainSQL.Web {

	/// <summary>The model of a form that <see cref="AjaxFormScope{T}"/> renders.</summary>
	public class AjaxFormModelBase : FormModelBase {

		/// <summary>The form's name, which is also the action of <c>FormController</c> it posts to.</summary>
		public virtual string FormName { get; set; }
	}
}