using DocumentFormat.OpenXml.Vml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using TorreControl.Models;
using TorreControl.Models.DTO;

namespace TorreControl.Services
{
    public class VentasService
    {
        private readonly EOMNotifyEntities _context;

        public VentasService(EOMNotifyEntities eOMNotifyEntities)
        {
            _context = eOMNotifyEntities;
        }

        public async Task<responseTotalForHeaderDTO> TotalForHeaderWeb(string dateFrom, string dateEnd)
        {
            try
            {
                string totalOrders = "0";
                string totalCompleteOrders = "0";
                string totalCanceledOrders = "0";


                var queryTotalOrders = @"
                    SELECT COUNT(DISTINCT order_number) AS total
                    FROM [dbo].[EOMNotification_Detail]
                    WHERE order_number in (
                    SELECT DISTINCT orden_number AS total
                    FROM [dbo].[EOMNotification_Header]
                    WHERE OrderStatus = 'Ordered'
                    AND transaction_date BETWEEN @dateFrom AND @dateEnd
                    )
                    AND item_status_description = 'Ordered'";

                string queryCompleteOrders = @"
                    SELECT COUNT(DISTINCT order_number) AS total
                    FROM [dbo].[EOMNotification_Detail]
                    where order_number in (
                    SELECT DISTINCT orden_number AS total
                    FROM [dbo].[EOMNotification_Header]
                    WHERE OrderStatus = 'Ordered'
                    AND transaction_date BETWEEN @dateFrom AND @dateEnd
                    )
                    AND item_status_description = 'Fulfilled'";

                string queryCanceledOrders = @"
                    SELECT COUNT(DISTINCT order_number) Canceladas
                    FROM [dbo].[EOMNotification_Detail]
                    WHERE order_number in (
                    SELECT DISTINCT orden_number AS total
                    FROM [dbo].[EOMNotification_Header]
                    WHERE OrderStatus = 'Ordered'
                    AND transaction_date BETWEEN @dateFrom AND @dateEnd
                    )
                    AND item_status_description in ('Cancelled')";

                totalOrders = (await _context.Database.SqlQuery<int>(
                    queryTotalOrders,
                    new SqlParameter("@dateFrom", dateFrom),
                    new SqlParameter("@dateEnd", dateEnd)
                ).FirstOrDefaultAsync()).ToString();

                totalCompleteOrders = (await _context.Database.SqlQuery<int>(
                    queryCompleteOrders,
                    new SqlParameter("@dateFrom", dateFrom),
                    new SqlParameter("@dateEnd", dateEnd)
                ).FirstOrDefaultAsync()).ToString();

                totalCanceledOrders = (await _context.Database.SqlQuery<int>(
                    queryCanceledOrders,
                    new SqlParameter("@dateFrom", dateFrom),
                    new SqlParameter("@dateEnd", dateEnd)
                ).FirstOrDefaultAsync()).ToString();

                return new responseTotalForHeaderDTO
                {
                    totalOrders = totalOrders,
                    totalCompleteOrders = totalCompleteOrders,
                    totalCanceledOrders = totalCanceledOrders
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los totales de encabezado", ex);
            }
        }

    }
}