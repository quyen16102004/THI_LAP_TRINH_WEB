using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

public class ProductSearchInput
{
    // Existing properties...

    public IEnumerable<SelectListItem> Provinces { get; set; }
}