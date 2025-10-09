using System.ComponentModel.DataAnnotations;

namespace dotnet_crud_api.Models.DTOs
{
    public class ProdukUpdateDto
    {
        [Required(ErrorMessage = "Nama produk harus diisi.")]
        public string Nama { get; set; } = string.Empty;

        [Range(0.01, 1000000, ErrorMessage = "Harga harus antara 0.01 dan 1.000.000.")]
        public decimal Harga { get; set; }

        [Required(ErrorMessage = "ID Kategori wajib diisi.")]
        public int KategoriId { get; set; }
    }
}
