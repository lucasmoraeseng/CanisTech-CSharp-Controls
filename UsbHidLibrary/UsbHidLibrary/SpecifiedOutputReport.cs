using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsbHidLibrary
{
    public class SpecifiedOutputReport : OutputReport
    {
        public SpecifiedOutputReport(HidDevice oDev) : base(oDev)
        {
        }

        /// <summary>
        /// Preenche o ReportID e copia os dados em Buffer[1..]. Retorna false se os dados não cabem.
        /// </summary>
        /// <param name="reportId">Report ID a enviar (byte colocado em Buffer[0])</param>
        /// <param name="data">Dados a enviar (copiados a partir de Buffer[1])</param>
        /// <returns>True se ok; false se não couberem</returns>
        public bool SendData(byte reportId, byte[] data)
        {
            byte[] arrBuff = Buffer;

            // precisa caber reportId + dados
            if (data == null) data = new byte[0];
            if (data.Length + 1 > arrBuff.Length)
            {
                return false;
            }

            arrBuff[0] = reportId;
            Array.Copy(data, 0, arrBuff, 1, data.Length);

            // atribui de volta (opcional — Buffer já referencia o array usado)
            Buffer = arrBuff;
            return true;
        }

        /// <summary>
        /// Compatibilidade: envia com ReportID = 0
        /// </summary>
        public bool SendData(byte[] data)
        {
            return SendData(0x00, data);
        }
    }
}
