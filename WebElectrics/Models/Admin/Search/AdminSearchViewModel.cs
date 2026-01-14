using System;
using System.Collections.Generic;
using WebElectrics.Models.Admin.Orders;
using WebElectrics.Models.Admin.Products;
using WebElectrics.Models.Admin.Users;

namespace WebElectrics.Models.Admin.Search;

public class AdminSearchViewModel
{
    public string Keyword { get; set; } = string.Empty;
    public AdminSearchResultsViewModel Results { get; set; } = new();
}

public class AdminSearchResultsViewModel
{
    public IReadOnlyList<AdminOrderListItemViewModel> Orders { get; set; } = Array.Empty<AdminOrderListItemViewModel>();
    public IReadOnlyList<AdminProductListItemViewModel> Products { get; set; } = Array.Empty<AdminProductListItemViewModel>();
    public IReadOnlyList<AdminUserListItemViewModel> Users { get; set; } = Array.Empty<AdminUserListItemViewModel>();
    
    public int TotalOrders { get; set; }
    public int TotalProducts { get; set; }
    public int TotalUsers { get; set; }
    public int TotalResults => TotalOrders + TotalProducts + TotalUsers;
}

