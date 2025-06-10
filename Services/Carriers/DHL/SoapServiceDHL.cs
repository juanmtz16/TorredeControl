

using System;
using System.Threading.Tasks;
using System.Web.Configuration;
using TorreControl.Models.Carrier;

namespace TorreControl.Services.Carriers.DHL { 

public class SoapService
{
    public SoapError Error { get; set; }
    private string DHLEndPoint = string.Empty;
    private string DHLEndPointTrack = string.Empty;

    public SoapService()
    {
        DHLEndPoint = WebConfigurationManager.AppSettings["DHLEndPoint"].ToString();

        DHLEndPointTrack = WebConfigurationManager.AppSettings["DHLEndPointTrack"].ToString();
    }

    public async Task<DHLRateResponse> GetRate(DHLRateRequest _DHLRate)
    {
        try
        {
            SoapClient ws = new SoapClient(DHLEndPoint);

            var _RateResponse = ws.RatePostAsync<DHLRateResponse>(GenerateXML.GetXMLRate(_DHLRate)).GetAwaiter().GetResult();


            if (_RateResponse == null)
            {
                Error = ws.GetLastError();

                return null;
            }

            return _RateResponse;

        }
        catch (Exception ex)
        {
            Error = new SoapError()
            {
                Detail = "Exception",
                Message = ex.Message
            };

            return null;
        }
    }

    public async Task<DHLShipmentResponse> GetShipping(DHLShipmentRequest _DHLShipment)
    {
        try
        {
            SoapClient ws = new SoapClient(DHLEndPoint);

            var _ShipmentResponse = ws.ShipmentPostAsync<DHLShipmentResponse>(GenerateXML.GetXMLShipping(_DHLShipment)).GetAwaiter().GetResult();

            if (_ShipmentResponse == null)
            {
                Error = ws.GetLastError();

                return null;
            }

            return _ShipmentResponse;

        }
        catch (Exception ex)
        {
            Error = new SoapError()
            {
                Detail = "Exception",
                Message = ex.Message
            };

            return null;
        }
    }

    public SoapError GetLastError()
    {
        return Error;
    }
}

}