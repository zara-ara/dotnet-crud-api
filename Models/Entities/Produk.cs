using System;
using System.ComponentModel.DataAnnotations;

namespace dotnet_crud_api.Models.Entities
{
    public class Produk
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama produk harus diisi.")]
        public string Nama { get; set; } = string.Empty;

        [Range(0.01, 1000000, ErrorMessage = "Harga harus antara 0.01 hingga 1.000.000.")]
        public decimal Harga { get; set; }

        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }

        public DateTime TanggalDibuat { get; set; } = DateTime.UtcNow;
    }
}
