using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco
{
    internal class Conta
    {
        public int Saldo { get; internal set; }

        internal void Sacar(decimal value)
        {
            throw new NotImplementedException();
        }
    }
}
