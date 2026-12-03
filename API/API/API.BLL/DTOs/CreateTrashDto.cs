using API.Repository.Models;

namespace API.API.BLL.DTOs
{
    public class CreateTrashDto
    {
        public string ZipCode { get; set; }
        public int HouseNumber { get; set; }
        public string? HouseNumberSuffix { get; set; }
    }
}
