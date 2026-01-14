using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Odbc;

namespace Aplikasi_Pendaftaran_Anggota
{
    internal class ClsKoneksi
    {
        public static OdbcCommand dml;
        public static OdbcDataReader dr;
        public static OdbcConnection koneksi;

        public void BukaKoneksi ()
        {
            koneksi = new OdbcConnection ("DSN=dbpendaftaran3");
            koneksi.Open ();
        }
    }
}
