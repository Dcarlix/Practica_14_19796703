using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace suma19796703
{
    [System.ComponentModel.DataAnnotations.Schema.Table("resultado")]
    public class Resultado
    {
		[PrimaryKey]
		[AutoIncrement]
		[System.ComponentModel.DataAnnotations.Schema.Column("id")]
		public int Id { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("numero1")]
		public string? Numero1 { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("numero2")]
		public string? Numero2 { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("suma")]
		public string? Suma { get; set; }
	}
}
