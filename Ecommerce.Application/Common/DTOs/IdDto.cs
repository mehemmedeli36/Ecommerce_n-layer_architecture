namespace Ecommerce.Application.Common.DTOs
{
    public record IdDto
    {
        public IdDto(int id)
        {
            Id = id;
        }
        public int Id { get;}
    }
}
