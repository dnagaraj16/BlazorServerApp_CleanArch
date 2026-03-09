namespace BlazorServerApp.Application.DTOs.Products
{

    public class ProductUpsertRequest
    {
        public int Id { get; set; } // 0 = insert
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
    public class ProductDto
    {
        public int Id { get; set; } // 0 = insert
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
