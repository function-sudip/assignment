using CleanArchitecture.Application.DTOs.Customers;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Application.DTOs.Orders
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmounht { get; set; }
        public string status { get; set; } = string.Empty;
        public CustomerDto? Customer { get; set; }
    }

    public class CreateOrderDto
    {
        public int CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal TotalAmounht { get; set; }
        public string status { get; set; } = string.Empty;
    }

    public class UpdateOrderDto
    {
        public int? CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal? TotalAmounht { get; set; }
        public string? status { get; set; }
    }
}
