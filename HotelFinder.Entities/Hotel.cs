using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelFinder.Entities
{
    public class Hotel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Key]: Bu nitelik, Id özelliğinin birincil anahtar (primary key) olduğunu belirtir. Her otel kaydını benzersiz bir şekilde tanımlamak için kullanılır.
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]: Bu nitelik, veritabanının bu özelliğe otomatik olarak bir değer atayacağını söyler.
        //Örneğin, SQL Server'da bu, bir kimlik sütunu (identity column) olarak oluşturulur ve her yeni kayıt için otomatik olarak artan bir sayı atar.
        public int Id { get; set; }
        [StringLength(50)]
        [Required]
        public string Name { get; set; }
        [StringLength(50)]
        [Required]
        public string City { get; set; }

    }
}
