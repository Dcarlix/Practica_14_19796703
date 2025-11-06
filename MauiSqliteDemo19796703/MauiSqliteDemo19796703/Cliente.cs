using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiSqliteDemo19796703
{
    [System.ComponentModel.DataAnnotations.Schema.Table("cliente")]
    public class Cliente
    {
        [PrimaryKey]
        [AutoIncrement]
        [System.ComponentModel.DataAnnotations.Schema.Column("id")]
        public int Id { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.Column("nombrecliente")]
        public string? NombreClient { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("movil")]
		public string? Movil { get; set; }
		[System.ComponentModel.DataAnnotations.Schema.Column("email")]
		public string? Email { get; set; }
    }
}
