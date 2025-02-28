<?xml version="1.0" encoding="utf-8"?>
<wsdl:definitions xmlns:tm="http://microsoft.com/wsdl/mime/textMatching/" xmlns:soapenc="http://schemas.xmlsoap.org/soap/encoding/" xmlns:mime="http://schemas.xmlsoap.org/wsdl/mime/" xmlns:tns="http://api.shopvisible.com/" xmlns:soap="http://schemas.xmlsoap.org/wsdl/soap/" xmlns:s="http://www.w3.org/2001/XMLSchema" xmlns:soap12="http://schemas.xmlsoap.org/wsdl/soap12/" xmlns:http="http://schemas.xmlsoap.org/wsdl/http/" targetNamespace="http://api.shopvisible.com/" xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">
  <wsdl:types>
    <s:schema elementFormDefault="qualified" targetNamespace="http://api.shopvisible.com/">
      <s:element name="UpdateItemStatus">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="UpdateItemStatusResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="UpdateItemStatusResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitReconciliationData">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundJson" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitReconciliationDataResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitReconciliationDataResult" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetAmountToCapture">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ExternalOrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetAmountToCaptureResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetAmountToCaptureResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="Balance">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CardNumber" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Cvc" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="HolderName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ExpiryMonth" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ExpiryYear" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="BalanceResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="BalanceResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="UpdateAdditionalOrderInfo">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="UpdateAdditionalOrderInfoResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="UpdateAdditionalOrderInfoResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitTenderType">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="XMLInbound" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitTenderTypeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitTenderTypeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmShippedOrder">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderShippedListXML" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CollectFunds" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="SendCustomerEmail" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CCCustomerEmail" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmShippedOrderResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmShippedOrderResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmShippedOrderSOAP">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="AdvanceShipNotices" nillable="true" type="tns:AdvancedShipNoticeCollection" />
            <s:element minOccurs="0" maxOccurs="1" name="CollectFunds" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="SendCustomerEmail" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CCCustomerEmail" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:complexType name="AdvancedShipNoticeCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="AdvanceShipNotice" type="tns:AdvancedShipNoticeDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="AdvancedShipNoticeDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingAddress1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ExternalOrderId" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingAddress2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingCity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingStateProvince" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingZip" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingPhone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerEmail" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShipDate" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LadingQuantity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="QuantitySent" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderLevelTrackingNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderLevelShipMethod" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Items" type="tns:AdvancedShipNoticeItemCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="Response" nillable="true" type="tns:ResponseDO" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="BaseDO" abstract="true" />
      <s:complexType name="ResponseOrderMessagesDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="OrderInfo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderMessages" type="tns:ResponseOrderMessageDetailCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ResponseOrderMessageDetailCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="MessageDetail" type="s:string" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ResponseOrderErrorsDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="OrderInfo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderErrors" type="tns:ResponseOrderErrorDetailCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ResponseOrderErrorDetailCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ErrorDetail" type="s:string" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ResponseOrderSuccessDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderStatusID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCustomerID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderInfo" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ResponseDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ResponseHasErrors" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseDescription" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseCustomReturn1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseCustomReturn2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseCustomReturn3" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseCustomReturn4" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseCustomReturn5" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseDebugging" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseOrderSuccess" type="tns:ResponseOrderSuccessCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseOrderErrors" type="tns:ResponseOrderErrorCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="ResponseOrderMessages" type="tns:ResponseOrderMessageCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ResponseOrderSuccessCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ResponseOrderSuccess" type="tns:ResponseOrderSuccessDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ResponseOrderErrorCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ResponseOrderError" type="tns:ResponseOrderErrorsDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ResponseOrderMessageCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ResponseOrderMessage" type="tns:ResponseOrderMessagesDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="AdvancedShipNoticeItemCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Item" type="tns:AdvancedShipNoticeItemDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="AdvancedShipNoticeItemDO">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="1" name="ItemID" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ExternalOrderId" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ItemShipDate" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ShipMethod" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="LineItemNumber" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ProductPartNo" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ProductPartNoAlternate" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ItemQuantitySent" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ItemSupplierId" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ItemSupplierName" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ItemShippingTracking" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="ItemAllowableCreditAmount" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="ItemAllowableCreditTax" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="ItemAllowableCreditShipping" nillable="true" type="s:decimal" />
          <s:element minOccurs="0" maxOccurs="1" name="ItemInvoiceNo" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="ItemInvoiceTax" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="ItemInvoiceShipping" nillable="true" type="s:decimal" />
        </s:sequence>
      </s:complexType>
      <s:element name="ConfirmShippedOrderSOAPResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmShippedOrderSOAPResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="CreditOrderSimple">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="TransactionID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CreditAmount" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CreditType" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ReasonCode" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Comments" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="CreditOrderSimpleResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="CreditOrderSimpleResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_Reauthorization">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="PayPalOrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Amount" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_ReauthorizationResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="PayPal_ReauthorizationResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_Capture">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="PayPalOrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Amount" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_CaptureResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="PayPal_CaptureResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_CaptureByOrderId">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="OrderId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="Amount" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_CaptureByOrderIdResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="PayPal_CaptureByOrderIdResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_Void">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="PayPalOrderID" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="PayPal_VoidResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="PayPal_VoidResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="CreditOrderDetailed">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundCreditXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="CreditOrderDetailedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="CreditOrderDetailedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrdersAndAllItemsExported">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ordersXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrdersAndAllItemsExportedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmOrdersAndAllItemsExportedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrder">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderConfirmationListXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmOrderResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderRMA">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderConfirmationListXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderRMAResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmOrderRMAResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderCreditReturns">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderCreditConfirmationListXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderCreditReturnsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmOrderCreditReturnsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderCredits">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderCreditConfirmationListXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderCreditsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmOrderCreditsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderByOrderNumber">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderNumber" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderByOrderNumberResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderByOrderNumberResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderHeaders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderHeadersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderHeadersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetShippedOrders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="supplierId" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetShippedOrdersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetShippedOrdersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetShippedOrdersAdvanced">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetShippedOrdersAdvancedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetShippedOrdersAdvancedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetShippedOrdersByAffiliateId">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="supplierId" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="AffiliateId" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetShippedOrdersByAffiliateIdResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetShippedOrdersByAffiliateIdResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetUnshippedOrders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="supplierId" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetUnshippedOrdersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetUnshippedOrdersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExportByCountry">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeList" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ExcludeList" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="supplierIds" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="buyersRemorseMinutes" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExportByCountryResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersToExportByCountryResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExportByCountrySOAP">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeList" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ExcludeList" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="supplierIds" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="buyersRemorseMinutes" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExportByCountrySOAPResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="Orders" type="tns:OrderCollection" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:complexType name="OrderCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Order" type="tns:OrderDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="xtraNotes" type="tns:ArrayOfString" />
              <s:element minOccurs="1" maxOccurs="1" name="LastModifiedDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderPaymentTypeId" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderNumber" nillable="true" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCustomer" type="tns:CustomerDO" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderContact" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="FirstName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LastName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderAuthCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAuthDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAuthAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="RequestToken" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="RequestID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CVVResponse" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AVSResponse" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SubscriberID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderDate" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmount" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountShipping" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountTax" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderTaxRateApplied" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderTaxCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountTotal" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountCoupon" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountBalance" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountDownPayment" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountPaid" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountGiftCard" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountCredit" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingAddress1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingAddress2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingCity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingStateProvince" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingZip" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingPhone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingFax" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingCountry" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderPOBlurb" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingCountryCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingCountryISOCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippingLocation" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderCardProcessing" type="tns:CCProcessing" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCardName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCardCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCardNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCardExp" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCardDisplay" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCardType" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderCardDisabled" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderPaymentType" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderStatus" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderStatusId" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderCouponID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCouponName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderComments" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderComeFrom" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderSalesPerson" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderSalesPersonNumber" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAffiliateType" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderDiscountDetailsTotal" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="originalSiteId" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCorporateAccountNo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCorporatePONo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderReferencePONo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderHeardFrom" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderPaymentId" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderAmazonOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderAmazonResult" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmazonSettled" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmazonDeposit" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderGoogleOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderGoogleResult" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderPayPalOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderPayPalBillingAgreementID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderPayPalResult" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderOverstockOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderEBillMeOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderIPAddress" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderSessionID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderChargeTax" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderBankName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderBankAccount" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderABARouting" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderTerms" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderTermsDue" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderGiftCardNumber" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderGiftWrapping" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderGiftWrappingCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderGiftWrappingMessage" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderFreightWhiteGlove" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderFreightAcc" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderExternalOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LineItemNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderAuths" type="tns:OrderAuthCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderShippings" type="tns:OrderShippingCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderItems" type="tns:ItemCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="ServiceTaxAuthorities" type="tns:ServiceTaxAuthorityCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCoupons" type="tns:OrderCouponCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderFraudScore" type="tns:OrderFraudScoreDO" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderAffiliate" type="tns:AffiliateDO" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAffliliateID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAffiliateID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ExternalAffId" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderAffiliateGroup" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCustomField1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCustomField2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCustomField3" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCustomField4" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCustomField5" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="BillingAddressID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderCustomerReview" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderPreOrderDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderSignatureWaived" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderPaymentUseFee" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderProcessingFee" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderGiftCards" type="tns:OrderGiftCardCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderCredits" type="tns:OrderCreditCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="CompleteExported" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData1" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData2" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData3" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData4" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData5" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomDataAdditionalInfo" nillable="true" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderEbayListingID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderBuyDotComOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderRoutingCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderUserAgent" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProfitCenterNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="PurchaseOrderNumber" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CampaignId" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="TierCartFee" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="TierQuantityDiscount" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderTracking" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OnlyShipCompleted" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderEWaste" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="showItemsPrice" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAmountShippingTax" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderModified" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderType" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderDutyAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="LastModifiedBy" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CultureCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AffiliateGroupBrand" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CurrencyCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderTimeZone" nillable="true" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AffiliateExternalID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LanguageISOCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LocaleID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AffiliateGroupExternalId" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Tenders" type="tns:TenderCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderGroups" type="tns:OrderGroups" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ArrayOfString">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="string" nillable="true" type="s:string" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="AVSMemberID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerCompany" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerFirstName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerLastName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerMiddleName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPrefix" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerSuffix" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerDateOfBirth" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerGender" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPreferredMethodOfContact" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPreferredLanguage" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerAddress1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerAddress2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerCity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerStateProvince" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPostalCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerCountry" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerCountryCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerCountryISOCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerEmail" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerPlainText" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPassword" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPhone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPhone2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPhone3" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPhone4" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerFax" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerNotes" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerCreateDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerModifiedDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerPromos" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerSMSPromos" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerCatalogPromos" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerNewCustomer" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerSaveCCInfo" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerEmailExported" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerGoogleBuyerID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerPayPalBuyerID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="BillingAddressIndex" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerShippingAddresses" type="tns:CustomerAlternateShippingCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerAlternatePayments" type="tns:CustomerAlternatePaymentCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerOrders" type="tns:OrderCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerSubscriptions" type="tns:CustomerSubscriptionCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerTierGroups" type="tns:CustomerTierGroupCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerTokens" type="tns:CustomerTokenCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerAffiliateCampaign" type="tns:AffiliateCampaignDO" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerExternalID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerThirdPartyEmailFlag" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerThirdPartyCatalogFlag" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerBMLAccountNumber" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="IsGuest" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="LoyaltyDiscount" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="CrmID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LanguagePreference" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomAnswers" type="tns:CustomerProfileAnswerCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerTierGroupAdmins" type="tns:CustomerTierGroupAdminCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerAlternateShippingCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerShippingAddress" type="tns:CustomerAlternateShippingDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerAlternateShippingDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="SalesId" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="FirstName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LastName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Company" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ExternalId" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DateCreated" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="FromPage" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="Active" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="AddressID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerEmail" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressNickname" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressContact" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="DestinationAddressIndex" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressLocation" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressAddress1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressAddress2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressCity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressState" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressZip" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressCountry" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressCountryCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressCountryISOCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressPhone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AddressCompany" type="s:string" />
            </s:sequence>
            <s:attribute name="defaultaddresstype" type="s:string" />
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerAlternatePaymentCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerAlternatePayment" type="tns:CustomerAlternatePaymentDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerAlternatePaymentDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="PaymentID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="CustomerID" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="SubscriberId" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentNickName" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentCardName" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentCardNumber" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentCardExp" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentCardType" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentCardCode" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentDisplay" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="PaymentAmount" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="Disabled" nillable="true" type="s:boolean" />
          <s:element minOccurs="0" maxOccurs="1" name="Token" type="s:string" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerSubscriptionCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Subscription" type="tns:CustomerSubscriptionDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerSubscriptionDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="ScheduleID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="RequestDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="ProcessingDate" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CompletedDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="DeclinedDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="Status" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OriginalOrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LastOrderID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="RenewalCount" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="Products" type="tns:ProductMinimumCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductMinimumCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Product" type="tns:ProductMinimumDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ProductMinimumDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ProductID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductPartNoAlternate" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductPartNo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductUPC" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductManufactureCountry" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductManufacturedState" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductSupplierID" type="tns:ProductSupplierCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra3" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra4" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra5" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra6" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra7" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra8" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra9" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductXtra10" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductDigital" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductHSCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionBinNumber" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemShipsInOwnBox" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="Price" type="tns:ProductPriceDO" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductSupplierCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ProductSupplier" type="tns:ProductSupplierDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ProductSupplierDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="SupplierID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierCompanyName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierEmail" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierPhone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierAddress" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierCity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierStateProvince" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierPostalCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierProductID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierQuantity" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierCost" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierRange" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierMargin" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierUpdateDate" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierComments" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierDiscontinued" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierSafetyStock" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierCountry" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierDistanceFromOrigin" nillable="true" type="s:double" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierCountryCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierCountryIsoCode" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductPriceDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="PriceProductID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceIncrementalPaymentLength" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceMSRPMin" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceMSRPMax" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceSale" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceMAP" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceCall" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PricePersonalization" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceOnSale" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceShippingDomestic" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceShippingInternational" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceGiftCardMin" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceGiftCardMax" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceGiftCardIncrement" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceBestOffer" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="SaleStartDateTime" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="SaleEndDateTime" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="PriceWholesale" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="WholeSaleOnSaleStartDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="WholeSaleOnSaleEndDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="WholeSaleOnSale" nillable="true" type="s:decimal" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerTierGroupCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerTierGroup" type="tns:CustomerTierGroupDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerTierGroupDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TierGroupID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="TierName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierStatus" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierDescription" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomDescription" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ImageName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LongDescription" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierAreaHeading" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ShowInMembersArea" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ExpirationDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="DiscountPercentageTier" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="DiscountPercentageSubscription" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="DiscountPercentageNonTier" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="FreeShippingOnOrders" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxExemptOnOrders" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="FraudAmountThreshold" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="FraudAmountQty" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="QuantityDiscountUsePercent" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="QuantityDiscountThreshold" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="QuantityDiscountAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="AllowBackOrder" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxonomyExclusive" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="MinimumOrderValue" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="HoldAllOrders" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ShippingHandling" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="CartFeeThreshold" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="CartFee" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddresses" type="tns:CustomerTierGroupAddressCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="PaymentTypes" type="tns:PaymentTypesCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="SubcatDiscounts" type="tns:SubcatDiscountCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="BrandDiscounts" type="tns:BrandDiscountCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="DefaultSupplier" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAdmins" type="tns:CustomerTierGroupAdminCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerTierGroupAddressCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerTierGroupAddress" type="tns:CustomerTierGroupAddressDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerTierGroupAddressDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TierGroupID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="TierGroupAddressID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressContact" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressCompany" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressLine1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressLine2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressCity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressPostalCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressState" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressCountry" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressPhone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAddressExternalID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="TierGroupAddressActive" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroup" type="tns:CustomerTierGroupDO" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="PaymentTypesCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="PaymentType" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="SubcatDiscountCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="SubcatDiscount" type="tns:SubcatDiscountDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="SubcatDiscountDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="SubcatID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="SubcatName" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="Discount" nillable="true" type="s:decimal" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="BrandDiscountCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="BrandDiscount" type="tns:BrandDiscountDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="BrandDiscountDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="BrandID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="BrandName" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="Discount" nillable="true" type="s:decimal" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerTierGroupAdminCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerTierGroupAdmin" type="tns:CustomerTierGroupAdminDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerTierGroupAdminDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TierGroupID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ExpirationDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAdmin" type="tns:CustomerDO" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroup" type="tns:CustomerTierGroupDO" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAdminPermissions" type="tns:CustomerTierGroupAdminPermissionsCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerTierGroupAdminPermissionsCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerTierGroupAdminPermissions" type="tns:CustomerTierGroupAdminPermissionsDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerTierGroupAdminPermissionsDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TierGroupID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="PermissionID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="PermissionName" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="PermissionActive" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroupAdminPermission" type="tns:CustomerDO" />
              <s:element minOccurs="0" maxOccurs="1" name="TierGroup" type="tns:CustomerTierGroupDO" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerTokenCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerToken" type="tns:CustomerTokenDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerTokenDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TokenID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="TokenGUID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SessionID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CustomerTokenAffiliates" type="tns:CustomerTokenAffilateCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="CustomerTokenAffilateCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerTokenAffiliate" type="tns:CustomerTokenAffilateDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerTokenAffilateDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TokenAffiliateID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="AffiliateID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="Page" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="PageVariables" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="PageDate" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="AffiliateCompany" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CampaignID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="CampaignDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="CampaignDescription" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CampaignType" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="AffiliateCampaignDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="CampaignID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateID" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCampaignDescription" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCampaignDate" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCampaignType" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCampaignPageName" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCampaignPageVariables" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCampaignPageDate" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateSource" nillable="true" type="s:boolean" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerProfileAnswerCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="CustomerAnswer" type="tns:CustomerProfileAnswerDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="CustomerProfileAnswerDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="Q_id" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="Q_text" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="Q_type_id" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="Question_group_id" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="AnswerID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="AnswerText" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:simpleType name="CCProcessing">
        <s:restriction base="s:string">
          <s:enumeration value="None" />
          <s:enumeration value="Authorize" />
          <s:enumeration value="Capture" />
        </s:restriction>
      </s:simpleType>
      <s:complexType name="OrderAuthCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="OrderAuth" type="tns:OrderAuthDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderAuthDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="OrderId" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DateAuthorized" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="AuthOrderNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CardAuthCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="AuthAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="AvailableAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="PriorAuthCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="RequestToken" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="RequestID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CVVResponse" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AVSResponse" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SubscriberID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SettlementData" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ReferenceNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="PaymentId" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderAuthID" type="s:decimal" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="OrderShippingCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="OrderShipping" type="tns:OrderShippingDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderShippingDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="OrderShippingId" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderId" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelTrackingNumber" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelCreateDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelOrderItems" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelBoxSize" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelBoxWeight" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelBoxCount" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelBoxServiceType" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelCarrierCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelVoid" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelServiceType" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelType" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelExported" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelPickListExported" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelFormType" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelImage2" type="s:base64Binary" />
              <s:element minOccurs="0" maxOccurs="1" name="LabelImage3" type="s:base64Binary" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelCommercialInvoiceExported" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelRMA" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="LabelSupplier" type="s:int" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ItemCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Item" type="tns:ItemDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
        <s:attribute name="lookupby" type="s:string" />
      </s:complexType>
      <s:complexType name="ItemDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="ItemID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderExternalOrderID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="Exported" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="Option1" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Option2">
                <s:complexType mixed="true">
                  <s:sequence>
                    <s:any />
                  </s:sequence>
                </s:complexType>
              </s:element>
              <s:element minOccurs="0" maxOccurs="1" name="Option1IDs" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemIndex" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemStatus" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemStatusId" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemProductID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemProduct" nillable="true" type="tns:ProductMinimumDO" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscounts" type="tns:DiscountCollection" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemOptions" type="tns:ProductOptionGroupMinimumCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemPrice" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemCost" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemQuantity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemQuantitySent" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemTotal" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemTax" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemShipping" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemCustomShipCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemShippingService" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemShippingTracking" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDistributor" type="tns:UserDO" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemNotes" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemReturnReason" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemReturnStatus" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemReturnType" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemPONumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemPOSentBy" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemPOShipper" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemPOShippingType" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemShippingType" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemAuthDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemRMA" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemRMADate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemShipDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemGiftWrap" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemAmazonOrderItemCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemOverstockOrderItemCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemSupplierCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemShippingId" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDeliveryDate" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemEstShippingDate" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ShipperId" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemLevelSupplierID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemLevelSupplierName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemGiftMessage" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemGiftCardCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemNextPurchaseOn" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemSubscNickname" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemSerials" type="tns:ProductSerialCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemAddressID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="AdjustAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="AdjustLabel" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemInvoiceNo" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemInvoiceTax" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemInvoiceShipping" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="Item_CouponAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemAPICaptured" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemGroupID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemCarrierID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemEWaste" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemBrand" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LineItemNumber" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="WishList_ID" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemTaxRate" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemShippingTaxRate" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemTaxIsExempt" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemTaxExemptCert" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemTaxIsManual" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemTaxGenInfo" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemTaxUnroundedAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscountDetailsTotal" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemTaxAuthorities" nillable="true" type="tns:ItemTaxAuthorityCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscountDetails" nillable="true" type="tns:ItemDiscountCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="DestinationStore" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDestinationStore" nillable="true" type="tns:DestinationStoreDO" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDutyAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData1" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData2" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData3" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData4" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomData5" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemCondition" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemReturnDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemShippingTax" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="OrderItemType" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DestinationStoreID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="MerchPONumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CartonNo" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="GiftWrapTaxAmount" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="GiftWrapTaxRate" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="FutureInventory" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemStockStatusID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemStockStatus" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemNsiDsi" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemCancelDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemCancelReason" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="GiftWrappingCost" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ReturnOption" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LineType" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DistributorId" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ShippingCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="DistributorPaymentID" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerReviewSent" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="FeedbackReminderSent" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="BuyDotComOrderItemCode" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ReshippedOrderID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemCaptures" type="tns:ItemCaptureCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="DiscountCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Discount" type="tns:DiscountDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="DiscountDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="DiscountCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DiscountAmount" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="DiscountType" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="DiscountDescription" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DiscountPercentage" type="s:decimal" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductOptionGroupMinimumCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ProductOptionGroup" type="tns:ProductOptionGroupMinimumDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ProductOptionGroupMinimumDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptions" type="tns:ProductOptionMinimumCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductOptionMinimumCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ProductOption" type="tns:ProductOptionMinimumDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ProductOptionMinimumDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionPartNo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionText" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionUPC" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionPartNoAlternate" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionBinNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionManufactureCountry" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionManufactureState" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionDescription" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="UserDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="Name" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CompanyName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Email" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Phone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Fax" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Address" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="City" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="StateProvince" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="PostalCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="Active" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="Avatar" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="IsSupplier" type="s:boolean" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductSerialCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ProductSerial" type="tns:ProductSerialDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ProductSerialDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="SerialID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="SerialNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="URL" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DateAssigned" nillable="true" type="s:dateTime" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ItemTaxAuthorityCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ItemTaxAuthority" type="tns:ItemTaxAuthorityDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ItemTaxAuthorityDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ItemTaxAuthorityID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="TaxAuthName" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthZoneID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthAmount" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthUnroundedAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthIsVAT" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="TaxAuthVATCode" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthRate" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthRuleID" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="TaxAuthNumber" nillable="true" type="s:int" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ItemDiscountCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ItemDiscount" type="tns:ItemDiscountDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ItemDiscountDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscountID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscNo" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscDesc" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscIsAtCost" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscAmount" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscLevel" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscIsLoyalty" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscIsEmployee" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscAuthorizedBy" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscAuthorizedByCaptureMethod" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscPromoNo" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscPromoName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscReasonCode" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscReasonDesc" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscGenInfo" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ItemDiscCouponNo" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ItemDiscPercent" nillable="true" type="s:decimal" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="DestinationStoreDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="DestinationStoreId" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="Name" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Address" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Address2" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="City" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="State" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Zip" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Country" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Company" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ExternalID" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierID" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ItemCaptureCollection">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="ItemID" nillable="true" type="s:int" />
          <s:element minOccurs="0" maxOccurs="unbounded" name="ItemCapture" type="tns:ItemCaptureDto" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ItemCaptureDto">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="ItemType" nillable="true" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="DateAuthorized" nillable="true" type="s:dateTime" />
          <s:element minOccurs="1" maxOccurs="1" name="AuthOrderNumber" nillable="true" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="AuthAmount" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderAuthID" type="s:long" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ServiceTaxAuthorityCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ServiceTaxAuthority" type="tns:ServiceTaxAuthorityDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ServiceTaxAuthorityDO">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="1" name="TaxAuthName" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthZoneID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthAmount" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthUnroundedAmount" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthIsVAT" type="s:boolean" />
          <s:element minOccurs="0" maxOccurs="1" name="TaxAuthVATCode" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthRate" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthRuleID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="TaxAuthNumber" type="s:int" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderCouponCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="OrderCoupon" type="tns:OrderCouponDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderCouponDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="RowID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="OrderID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="CouponID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="CouponAmount" type="s:decimal" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="OrderFraudScoreDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="FraudScoreID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderID" nillable="true" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="Type" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="TransactionID" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="Result" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="ReviewDate" nillable="true" type="s:dateTime" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="AffiliateDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateID" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCompany" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateSSN" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliatePayableTo" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateContact" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateAddress1" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateAddress2" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCity" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateState" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateCountry" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateZip" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliatePhone" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateFax" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateEmail" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateCreateTime" nillable="true" type="s:dateTime" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateURL" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateCommission" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateFlatRate" nillable="true" type="s:boolean" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateMinOrderAmount" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateCPC" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateOverwiteNotification" nillable="true" type="s:boolean" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateLogoURL" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="AffiliateGroupID" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliateUserName" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AffiliatePassword" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ExternalID" type="s:string" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderGiftCardCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="OrderGiftCard" type="tns:OrderGiftCardDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderGiftCardDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="OrderGiftCardID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderID" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="OrderGiftCardNo" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="OrderGiftCardTransID" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderGiftCardAmt" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderGiftCardAmtCaptured" type="s:decimal" />
          <s:element minOccurs="0" maxOccurs="1" name="OrderGiftCardPin" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderGiftCardBalanceCaptured" type="s:decimal" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderCreditCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="OrderCredit" type="tns:OrderCreditDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderCreditDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="AmazonOrderDate" nillable="true" type="s:dateTime" />
          <s:element minOccurs="0" maxOccurs="1" name="AmazonOrderNumber" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AmazonOrderId" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="CreditID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderNumber" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="ItemID" nillable="true" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="CardType" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ExternalTransactionNumber" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="PaymentTypeId" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="ProductName" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ProductPartNo" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="AlternatePartNo" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="UPC" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="OptionUPC" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="OptionId" type="s:decimal" />
          <s:element minOccurs="0" maxOccurs="1" name="CreditType" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="CreditAmount" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="CreditDate" nillable="true" type="s:dateTime" />
          <s:element minOccurs="0" maxOccurs="1" name="CreditReason" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="CustomerID" nillable="true" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="OrderItems" type="tns:ItemCollection" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="TenderCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Tender" type="tns:TenderDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="TenderDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="TenderID" type="s:long" />
          <s:element minOccurs="1" maxOccurs="1" name="ExternalTenderTypeID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="TenderType" nillable="true" type="tns:TenderTypeDO" />
          <s:element minOccurs="1" maxOccurs="1" name="TenderTypeID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="OrderID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="TransactionDateTime" nillable="true" type="s:dateTime" />
          <s:element minOccurs="1" maxOccurs="1" name="TenderAmount" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="ExchangeRate" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="ForeignAmount" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="CurrencyCode" nillable="true" type="s:string" />
          <s:element minOccurs="1" maxOccurs="1" name="AlternateExchangeRate" nillable="true" type="s:decimal" />
          <s:element minOccurs="1" maxOccurs="1" name="IsChange" type="s:boolean" />
          <s:element minOccurs="1" maxOccurs="1" name="IsForeignFlag" type="s:boolean" />
          <s:element minOccurs="1" maxOccurs="1" name="TenderAuths" nillable="true" type="tns:TenderAuthCollection" />
          <s:element minOccurs="0" maxOccurs="1" name="TenderCCDebitDetail" type="tns:TenderCCDebitDetailDO" />
          <s:element minOccurs="0" maxOccurs="1" name="TenderMiscDetail" type="tns:TenderMiscDetailDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="TenderTypeDO">
        <s:sequence>
          <s:element minOccurs="1" maxOccurs="1" name="TenderTypeID" type="s:int" />
          <s:element minOccurs="1" maxOccurs="1" name="ExternalTenderTypeID" type="s:int" />
          <s:element minOccurs="0" maxOccurs="1" name="TenderTypeCode" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="CurrencyCode" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="TenderTypeName" type="s:string" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="TenderAuthCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="TenderAuth" type="tns:TenderAuthDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="TenderAuthDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TenderID" type="s:long" />
              <s:element minOccurs="1" maxOccurs="1" name="IsCATAuth" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="AuthResultCode" nillable="true" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="AuthCodeNumber" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="TenderAuthID" type="s:long" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="TenderCCDebitDetailDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TenderID" type="s:long" />
              <s:element minOccurs="1" maxOccurs="1" name="TenderCardID" type="s:long" />
              <s:element minOccurs="1" maxOccurs="1" name="CardCaptureMethod" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="TransactionToken" nillable="true" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="TenderCard" type="tns:TenderCardDO" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="TenderCardDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TenderCardID" type="s:long" />
              <s:element minOccurs="1" maxOccurs="1" name="CustomerID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="CardName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="CardNumber" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Last4Digits" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="CardExpDate" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="CardToken" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="TenderMiscDetailDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="TenderID" type="s:long" />
              <s:element minOccurs="1" maxOccurs="1" name="Account" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="Balance" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="CardCaptureMethod" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="IsKeyed" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="IsOffLine" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="IsCheck" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="IsValueCard" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="IsValueCert" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="IsVoucher" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="MicrNumber" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="SeqNumber" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="SerialNumber" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="TraceCode" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ValCertNumber" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ValCertType" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="BankNumber" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="TransitNumber" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="DLCCNumber" nillable="true" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="LocationCode" nillable="true" type="s:string" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="OrderGroups">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="OrderGroup" type="tns:OrderGroup" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderGroup">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="1" name="DestinationAddressIndex" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="BillingAddressIndex" type="s:string" />
          <s:element minOccurs="0" maxOccurs="1" name="ItemSet" type="tns:ItemSet" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ItemSet">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ItemIndex" type="s:string" />
        </s:sequence>
      </s:complexType>
      <s:element name="GetOrdersWithTransactionShippingToExport">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="supplierIds" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="buyersRemorseMinutes" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersWithTransactionShippingToExportResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersWithTransactionShippingToExportResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByStatus">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="StatusId" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByStatusResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersByStatusResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExport">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="supplierIds" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="buyersRemorseMinutes" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExportResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersToExportResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExportAdvanced">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersToExportAdvancedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersToExportAdvancedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ResetOrdersForExportAdvanced">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderConfirmationListXML" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ResetOrdersForExportAdvancedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ResetOrdersForExportAdvancedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderCreditReturnsToExport">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderCreditReturnsToExportResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderCreditReturnsToExportResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderItemsASNExported">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ordersXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrderItemsASNExportedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmOrderItemsASNExportedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrdersExported">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ordersXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmOrdersExportedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmOrdersExportedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersForRMA">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersForRMAResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersForRMAResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderByOrderIDItemID">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ItemIDList" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderByOrderIDItemIDResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderByOrderIDItemIDResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderCreditsAmazon">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderCreditsAmazonResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderCreditsAmazonResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderCredits">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderCreditsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderCreditsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByDateRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByDateRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersByDateRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByDateTimeRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByDateTimeRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersByDateTimeRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersByDateRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersByDateRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetChangedOrdersByDateRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersByDateRangeAdvanced">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersByDateRangeAdvancedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetChangedOrdersByDateRangeAdvancedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByDateTimeRangeByPage">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="pageNo" type="s:int" />
            <s:element minOccurs="1" maxOccurs="1" name="recsPerPage" type="s:int" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByDateTimeRangeByPageResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersByDateTimeRangeByPageResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersWithTransactionShippingToExportByDateRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersWithTransactionShippingToExportByDateRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersWithTransactionShippingToExportByDateRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersWithTransactionShippingToExportByDateTimeRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersWithTransactionShippingToExportByDateTimeRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersWithTransactionShippingToExportByDateRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetChangedOrdersWithTransactionShippingToExportByDateRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetOrderStatus">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="OrderId" type="s:int" />
            <s:element minOccurs="1" maxOccurs="1" name="StatusId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="NoteText" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetOrderStatusResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SetOrderStatusResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetOrderStatusAdvanced">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="OrderId" type="s:int" />
            <s:element minOccurs="1" maxOccurs="1" name="StatusId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="NoteText" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetOrderStatusAdvancedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SetOrderStatusAdvancedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetOrderStatusByExternalIDs">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ExternalOrderID" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="StatusId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="NoteText" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetOrderStatusByExternalIDsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SetOrderStatusByExternalIDsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetItemStatus">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="OrderId" type="s:int" />
            <s:element minOccurs="1" maxOccurs="1" name="ItemId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="PartNumber" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="StatusId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="NoteText" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetItemStatusResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SetItemStatusResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetItemStatusAdvanced">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="OrderId" type="s:int" />
            <s:element minOccurs="1" maxOccurs="1" name="ItemId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="PartNumber" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="StatusId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="NoteText" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="bSendEmail" type="s:boolean" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetItemStatusAdvancedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SetItemStatusAdvancedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetItemStatusByExternalIDs">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ExternalOrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="LineItemNumber" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="PartNumber" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="StatusId" type="s:int" />
            <s:element minOccurs="0" maxOccurs="1" name="NoteText" type="s:string" />
            <s:element minOccurs="1" maxOccurs="1" name="bSendEmail" type="s:boolean" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SetItemStatusByExternalIDsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SetItemStatusByExternalIDsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByLastOrderNumber">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="LastOrderNumber" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByLastOrderNumberResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersByLastOrderNumberResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByCustomerEmail">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CustomerEmail" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByCustomerEmailResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersByCustomerEmailResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByCustomerName">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CustomerName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="IncludeCustomerInfo" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrdersByCustomerNameResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrdersByCustomerNameResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ProcessPayment">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ProcessPaymentResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ProcessPaymentResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitNewOrders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="UpdateInventory" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitNewOrdersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitNewOrdersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitNewOrdersWithPayment">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="UpdateInventory" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="PaymentType" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitNewOrdersWithPaymentResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitNewOrdersWithPaymentResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitNewOrdersWithPaymentAdvanced">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitNewOrdersWithPaymentAdvancedResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitNewOrdersWithPaymentAdvancedResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitInStoreReturns">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitInStoreReturnsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitInStoreReturnsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitOrderRMAs">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitOrderRMAsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitOrderRMAsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderNotesByOrderNumber">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderNumber" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderNotesByOrderNumberResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderNotesByOrderNumberResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderNotesByDateRange">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateStart" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="DateEnd" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderNotesByDateRangeResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderNotesByDateRangeResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ValidateNewOrders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ValidateNewOrdersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ValidateNewOrdersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="UpdatePurchaseOrders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="InboundXML" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="UpdatePurchaseOrdersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="UpdatePurchaseOrdersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitOrderNote">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderNote" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitOrderNoteResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="SubmitOrderNoteResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitOrderNoteSOAP">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderNote" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="SubmitOrderNoteSOAPResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="1" maxOccurs="1" name="Response" nillable="true" type="tns:ResponseDO" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetPurchaseOrders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetPurchaseOrdersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetPurchaseOrdersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetPurchaseOrdersSOAP">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetPurchaseOrdersSOAPResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="OrderPOs" type="tns:OrderPOCollection" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:complexType name="OrderPOCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="OrderPO" type="tns:OrderPODO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderPODO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="POID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="Suppliers" type="tns:SupplierCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="StatusID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="DateCreated" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="DateSent" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="DateToShip" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="DateComplete" nillable="true" type="s:dateTime" />
              <s:element minOccurs="0" maxOccurs="1" name="ShippingMethod" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ShippingMethodAccount" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="PaymentTerms" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="Notes" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="IssueNotes" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ShippingCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="Products" type="tns:OrderPOProductCollection" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="SupplierCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Supplier" type="tns:SupplierDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="SupplierDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="SupplierID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierEmail" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierCompanyName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierPhone" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierFax" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierAddress" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierCity" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierState" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="SupplierZip" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierDropShipper" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="SupplierLocalPickup" nillable="true" type="s:boolean" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="OrderPOProductCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="Product" type="tns:OrderPOProductDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="OrderPOProductDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="POID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="DateReceived" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="QtyOrdered" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="QtyReceived" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="QtyOut" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="CostPer" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ShippingCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductDetails" type="tns:ProductMinimumDO" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionDetails" type="tns:ProductOptionDO" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductOptionDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionActive" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionGroupID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionValue" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionText" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionSystemShippingAmount" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionColor" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionSize" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionCurrency" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionDisplayOrder" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionWeight" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionQuantity" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionImage" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionUPC" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionSwatch" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionDescription" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionOversized" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionHeight" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionWidth" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionLength" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionInOverstock" nillable="true" type="s:boolean" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionAlternatePartNo" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionSubWeight" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionRegularCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="InventoryStatus_ID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="InventoryStatus" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionManufactureCountry" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionCost" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionAmazonSKU" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionQtyThresholdLow" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionQtyThresholdHigh" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionBinNo" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionWholesaleMarkup" nillable="true" type="s:decimal" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionImages" type="tns:ProductOptionImageCollection" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionIsAmazonFBA" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionAmazonFBASKU" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionNonDiscountable" nillable="true" type="s:boolean" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionWholesaleOnSale" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionWholesaleOnSaleStartDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionWholesaleOnSaleEndDate" nillable="true" type="s:dateTime" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionCustomFreight" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionStatus" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ExternalID" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionInStockThreshold" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionMaximumCartQty" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionNsiDsi" nillable="true" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionMsrp" nillable="true" type="s:decimal" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionFutureStockStatusID" nillable="true" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionFutureStockStatus" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionFutureQuantity" type="s:int" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:complexType name="ProductOptionImageCollection">
        <s:sequence>
          <s:element minOccurs="0" maxOccurs="unbounded" name="ProductOptionImage" type="tns:ProductOptionImageDO" />
          <s:element minOccurs="0" maxOccurs="1" name="Response" type="tns:ResponseDO" />
        </s:sequence>
      </s:complexType>
      <s:complexType name="ProductOptionImageDO">
        <s:complexContent mixed="false">
          <s:extension base="tns:BaseDO">
            <s:sequence>
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionImageID" type="s:int" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionID" type="s:int" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionImageName" type="s:string" />
              <s:element minOccurs="0" maxOccurs="1" name="ProductOptionImageCaption" type="s:string" />
              <s:element minOccurs="1" maxOccurs="1" name="ProductOptionImageDisplayOrder" type="s:int" />
            </s:sequence>
          </s:extension>
        </s:complexContent>
      </s:complexType>
      <s:element name="ConfirmPurchaseOrders">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderPOConfirmationListXML" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="ConfirmPurchaseOrdersResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ConfirmPurchaseOrdersResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderDetailsByOrderNumber">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderDetailsByOrderNumberResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderDetailsByOrderNumberResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderStatistics">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="GetOrderStatisticsResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="GetOrderStatisticsResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="IssueShippingFeeCredit">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="ClientName" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="Guid" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="OrderID" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ShippingFeeAmount" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="CreditReason" type="s:string" />
            <s:element minOccurs="0" maxOccurs="1" name="ProcessingOptions" type="s:string" />
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="IssueShippingFeeCreditResponse">
        <s:complexType>
          <s:sequence>
            <s:element minOccurs="0" maxOccurs="1" name="IssueShippingFeeCreditResult">
              <s:complexType mixed="true">
                <s:sequence>
                  <s:any />
                </s:sequence>
              </s:complexType>
            </s:element>
          </s:sequence>
        </s:complexType>
      </s:element>
      <s:element name="string" nillable="true" type="s:string" />
      <s:element name="Orders" type="tns:OrderCollection" />
      <s:element name="Response" nillable="true" type="tns:ResponseDO" />
      <s:element name="OrderPOs" type="tns:OrderPOCollection" />
    </s:schema>
  </wsdl:types>
  <wsdl:message name="UpdateItemStatusSoapIn">
    <wsdl:part name="parameters" element="tns:UpdateItemStatus" />
  </wsdl:message>
  <wsdl:message name="UpdateItemStatusSoapOut">
    <wsdl:part name="parameters" element="tns:UpdateItemStatusResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitReconciliationDataSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitReconciliationData" />
  </wsdl:message>
  <wsdl:message name="SubmitReconciliationDataSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitReconciliationDataResponse" />
  </wsdl:message>
  <wsdl:message name="GetAmountToCaptureSoapIn">
    <wsdl:part name="parameters" element="tns:GetAmountToCapture" />
  </wsdl:message>
  <wsdl:message name="GetAmountToCaptureSoapOut">
    <wsdl:part name="parameters" element="tns:GetAmountToCaptureResponse" />
  </wsdl:message>
  <wsdl:message name="BalanceSoapIn">
    <wsdl:part name="parameters" element="tns:Balance" />
  </wsdl:message>
  <wsdl:message name="BalanceSoapOut">
    <wsdl:part name="parameters" element="tns:BalanceResponse" />
  </wsdl:message>
  <wsdl:message name="UpdateAdditionalOrderInfoSoapIn">
    <wsdl:part name="parameters" element="tns:UpdateAdditionalOrderInfo" />
  </wsdl:message>
  <wsdl:message name="UpdateAdditionalOrderInfoSoapOut">
    <wsdl:part name="parameters" element="tns:UpdateAdditionalOrderInfoResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitTenderTypeSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitTenderType" />
  </wsdl:message>
  <wsdl:message name="SubmitTenderTypeSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitTenderTypeResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmShippedOrder" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmShippedOrderResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderSOAPSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmShippedOrderSOAP" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderSOAPSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmShippedOrderSOAPResponse" />
  </wsdl:message>
  <wsdl:message name="CreditOrderSimpleSoapIn">
    <wsdl:part name="parameters" element="tns:CreditOrderSimple" />
  </wsdl:message>
  <wsdl:message name="CreditOrderSimpleSoapOut">
    <wsdl:part name="parameters" element="tns:CreditOrderSimpleResponse" />
  </wsdl:message>
  <wsdl:message name="PayPal_ReauthorizationSoapIn">
    <wsdl:part name="parameters" element="tns:PayPal_Reauthorization" />
  </wsdl:message>
  <wsdl:message name="PayPal_ReauthorizationSoapOut">
    <wsdl:part name="parameters" element="tns:PayPal_ReauthorizationResponse" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureSoapIn">
    <wsdl:part name="parameters" element="tns:PayPal_Capture" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureSoapOut">
    <wsdl:part name="parameters" element="tns:PayPal_CaptureResponse" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureByOrderIdSoapIn">
    <wsdl:part name="parameters" element="tns:PayPal_CaptureByOrderId" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureByOrderIdSoapOut">
    <wsdl:part name="parameters" element="tns:PayPal_CaptureByOrderIdResponse" />
  </wsdl:message>
  <wsdl:message name="PayPal_VoidSoapIn">
    <wsdl:part name="parameters" element="tns:PayPal_Void" />
  </wsdl:message>
  <wsdl:message name="PayPal_VoidSoapOut">
    <wsdl:part name="parameters" element="tns:PayPal_VoidResponse" />
  </wsdl:message>
  <wsdl:message name="CreditOrderDetailedSoapIn">
    <wsdl:part name="parameters" element="tns:CreditOrderDetailed" />
  </wsdl:message>
  <wsdl:message name="CreditOrderDetailedSoapOut">
    <wsdl:part name="parameters" element="tns:CreditOrderDetailedResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersAndAllItemsExportedSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmOrdersAndAllItemsExported" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersAndAllItemsExportedSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmOrdersAndAllItemsExportedResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmOrder" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmOrderResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderRMASoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmOrderRMA" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderRMASoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmOrderRMAResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditReturnsSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmOrderCreditReturns" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditReturnsSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmOrderCreditReturnsResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditsSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmOrderCredits" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditsSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmOrderCreditsResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderNumberSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderByOrderNumber" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderNumberSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderByOrderNumberResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderHeadersSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderHeaders" />
  </wsdl:message>
  <wsdl:message name="GetOrderHeadersSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderHeadersResponse" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersSoapIn">
    <wsdl:part name="parameters" element="tns:GetShippedOrders" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersSoapOut">
    <wsdl:part name="parameters" element="tns:GetShippedOrdersResponse" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersAdvancedSoapIn">
    <wsdl:part name="parameters" element="tns:GetShippedOrdersAdvanced" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersAdvancedSoapOut">
    <wsdl:part name="parameters" element="tns:GetShippedOrdersAdvancedResponse" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersByAffiliateIdSoapIn">
    <wsdl:part name="parameters" element="tns:GetShippedOrdersByAffiliateId" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersByAffiliateIdSoapOut">
    <wsdl:part name="parameters" element="tns:GetShippedOrdersByAffiliateIdResponse" />
  </wsdl:message>
  <wsdl:message name="GetUnshippedOrdersSoapIn">
    <wsdl:part name="parameters" element="tns:GetUnshippedOrders" />
  </wsdl:message>
  <wsdl:message name="GetUnshippedOrdersSoapOut">
    <wsdl:part name="parameters" element="tns:GetUnshippedOrdersResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersToExportByCountry" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersToExportByCountryResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySOAPSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersToExportByCountrySOAP" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySOAPSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersToExportByCountrySOAPResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersWithTransactionShippingToExport" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersWithTransactionShippingToExportResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByStatusSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersByStatus" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByStatusSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersByStatusResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersToExport" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersToExportResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportAdvancedSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersToExportAdvanced" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportAdvancedSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersToExportAdvancedResponse" />
  </wsdl:message>
  <wsdl:message name="ResetOrdersForExportAdvancedSoapIn">
    <wsdl:part name="parameters" element="tns:ResetOrdersForExportAdvanced" />
  </wsdl:message>
  <wsdl:message name="ResetOrdersForExportAdvancedSoapOut">
    <wsdl:part name="parameters" element="tns:ResetOrdersForExportAdvancedResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditReturnsToExportSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderCreditReturnsToExport" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditReturnsToExportSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderCreditReturnsToExportResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderItemsASNExportedSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmOrderItemsASNExported" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderItemsASNExportedSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmOrderItemsASNExportedResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersExportedSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmOrdersExported" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersExportedSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmOrdersExportedResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersForRMASoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersForRMA" />
  </wsdl:message>
  <wsdl:message name="GetOrdersForRMASoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersForRMAResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderIDItemIDSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderByOrderIDItemID" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderIDItemIDSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderByOrderIDItemIDResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsAmazonSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderCreditsAmazon" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsAmazonSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderCreditsAmazonResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderCredits" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderCreditsResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersByDateRange" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersByDateRangeResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersByDateTimeRange" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersByDateTimeRangeResponse" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersByDateRange" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersByDateRangeResponse" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeAdvancedSoapIn">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersByDateRangeAdvanced" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeAdvancedSoapOut">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersByDateRangeAdvancedResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeByPageSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersByDateTimeRangeByPage" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeByPageSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersByDateTimeRangeByPageResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersWithTransactionShippingToExportByDateRange" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersWithTransactionShippingToExportByDateRangeResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateTimeRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersWithTransactionShippingToExportByDateTimeRange" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateTimeRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersWithTransactionShippingToExportByDateTimeRangeResponse" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersWithTransactionShippingToExportByDateRange" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersWithTransactionShippingToExportByDateRangeResponse" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRange" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeResponse" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusSoapIn">
    <wsdl:part name="parameters" element="tns:SetOrderStatus" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusSoapOut">
    <wsdl:part name="parameters" element="tns:SetOrderStatusResponse" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusAdvancedSoapIn">
    <wsdl:part name="parameters" element="tns:SetOrderStatusAdvanced" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusAdvancedSoapOut">
    <wsdl:part name="parameters" element="tns:SetOrderStatusAdvancedResponse" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusByExternalIDsSoapIn">
    <wsdl:part name="parameters" element="tns:SetOrderStatusByExternalIDs" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusByExternalIDsSoapOut">
    <wsdl:part name="parameters" element="tns:SetOrderStatusByExternalIDsResponse" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusSoapIn">
    <wsdl:part name="parameters" element="tns:SetItemStatus" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusSoapOut">
    <wsdl:part name="parameters" element="tns:SetItemStatusResponse" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusAdvancedSoapIn">
    <wsdl:part name="parameters" element="tns:SetItemStatusAdvanced" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusAdvancedSoapOut">
    <wsdl:part name="parameters" element="tns:SetItemStatusAdvancedResponse" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusByExternalIDsSoapIn">
    <wsdl:part name="parameters" element="tns:SetItemStatusByExternalIDs" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusByExternalIDsSoapOut">
    <wsdl:part name="parameters" element="tns:SetItemStatusByExternalIDsResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByLastOrderNumberSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersByLastOrderNumber" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByLastOrderNumberSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersByLastOrderNumberResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerEmailSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersByCustomerEmail" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerEmailSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersByCustomerEmailResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerNameSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrdersByCustomerName" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerNameSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrdersByCustomerNameResponse" />
  </wsdl:message>
  <wsdl:message name="ProcessPaymentSoapIn">
    <wsdl:part name="parameters" element="tns:ProcessPayment" />
  </wsdl:message>
  <wsdl:message name="ProcessPaymentSoapOut">
    <wsdl:part name="parameters" element="tns:ProcessPaymentResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitNewOrders" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitNewOrdersResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitNewOrdersWithPayment" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitNewOrdersWithPaymentResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentAdvancedSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitNewOrdersWithPaymentAdvanced" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentAdvancedSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitNewOrdersWithPaymentAdvancedResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitInStoreReturnsSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitInStoreReturns" />
  </wsdl:message>
  <wsdl:message name="SubmitInStoreReturnsSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitInStoreReturnsResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderRMAsSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitOrderRMAs" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderRMAsSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitOrderRMAsResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByOrderNumberSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderNotesByOrderNumber" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByOrderNumberSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderNotesByOrderNumberResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByDateRangeSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderNotesByDateRange" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByDateRangeSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderNotesByDateRangeResponse" />
  </wsdl:message>
  <wsdl:message name="ValidateNewOrdersSoapIn">
    <wsdl:part name="parameters" element="tns:ValidateNewOrders" />
  </wsdl:message>
  <wsdl:message name="ValidateNewOrdersSoapOut">
    <wsdl:part name="parameters" element="tns:ValidateNewOrdersResponse" />
  </wsdl:message>
  <wsdl:message name="UpdatePurchaseOrdersSoapIn">
    <wsdl:part name="parameters" element="tns:UpdatePurchaseOrders" />
  </wsdl:message>
  <wsdl:message name="UpdatePurchaseOrdersSoapOut">
    <wsdl:part name="parameters" element="tns:UpdatePurchaseOrdersResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitOrderNote" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitOrderNoteResponse" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSOAPSoapIn">
    <wsdl:part name="parameters" element="tns:SubmitOrderNoteSOAP" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSOAPSoapOut">
    <wsdl:part name="parameters" element="tns:SubmitOrderNoteSOAPResponse" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSoapIn">
    <wsdl:part name="parameters" element="tns:GetPurchaseOrders" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSoapOut">
    <wsdl:part name="parameters" element="tns:GetPurchaseOrdersResponse" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSOAPSoapIn">
    <wsdl:part name="parameters" element="tns:GetPurchaseOrdersSOAP" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSOAPSoapOut">
    <wsdl:part name="parameters" element="tns:GetPurchaseOrdersSOAPResponse" />
  </wsdl:message>
  <wsdl:message name="ConfirmPurchaseOrdersSoapIn">
    <wsdl:part name="parameters" element="tns:ConfirmPurchaseOrders" />
  </wsdl:message>
  <wsdl:message name="ConfirmPurchaseOrdersSoapOut">
    <wsdl:part name="parameters" element="tns:ConfirmPurchaseOrdersResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderDetailsByOrderNumberSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderDetailsByOrderNumber" />
  </wsdl:message>
  <wsdl:message name="GetOrderDetailsByOrderNumberSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderDetailsByOrderNumberResponse" />
  </wsdl:message>
  <wsdl:message name="GetOrderStatisticsSoapIn">
    <wsdl:part name="parameters" element="tns:GetOrderStatistics" />
  </wsdl:message>
  <wsdl:message name="GetOrderStatisticsSoapOut">
    <wsdl:part name="parameters" element="tns:GetOrderStatisticsResponse" />
  </wsdl:message>
  <wsdl:message name="IssueShippingFeeCreditSoapIn">
    <wsdl:part name="parameters" element="tns:IssueShippingFeeCredit" />
  </wsdl:message>
  <wsdl:message name="IssueShippingFeeCreditSoapOut">
    <wsdl:part name="parameters" element="tns:IssueShippingFeeCreditResponse" />
  </wsdl:message>
  <wsdl:message name="UpdateItemStatusHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="UpdateItemStatusHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitReconciliationDataHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundJson" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitReconciliationDataHttpGetOut">
    <wsdl:part name="Body" element="tns:string" />
  </wsdl:message>
  <wsdl:message name="GetAmountToCaptureHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ExternalOrderID" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetAmountToCaptureHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="BalanceHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="CardNumber" type="s:string" />
    <wsdl:part name="Cvc" type="s:string" />
    <wsdl:part name="HolderName" type="s:string" />
    <wsdl:part name="ExpiryMonth" type="s:string" />
    <wsdl:part name="ExpiryYear" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="BalanceHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="UpdateAdditionalOrderInfoHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="UpdateAdditionalOrderInfoHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitTenderTypeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="XMLInbound" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitTenderTypeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderShippedListXML" type="s:string" />
    <wsdl:part name="CollectFunds" type="s:string" />
    <wsdl:part name="SendCustomerEmail" type="s:string" />
    <wsdl:part name="CCCustomerEmail" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="CreditOrderSimpleHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="TransactionID" type="s:string" />
    <wsdl:part name="CreditAmount" type="s:string" />
    <wsdl:part name="CreditType" type="s:string" />
    <wsdl:part name="ReasonCode" type="s:string" />
    <wsdl:part name="Comments" type="s:string" />
  </wsdl:message>
  <wsdl:message name="CreditOrderSimpleHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_ReauthorizationHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="PayPalOrderID" type="s:string" />
    <wsdl:part name="Amount" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_ReauthorizationHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="PayPalOrderID" type="s:string" />
    <wsdl:part name="Amount" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureByOrderIdHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="Amount" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureByOrderIdHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_VoidHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="PayPalOrderID" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_VoidHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="CreditOrderDetailedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundCreditXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="CreditOrderDetailedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersAndAllItemsExportedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ordersXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersAndAllItemsExportedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderRMAHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderRMAHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditReturnsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderCreditConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditReturnsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderCreditConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderNumberHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderNumber" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderNumberHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderHeadersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderHeadersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersAdvancedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersAdvancedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersByAffiliateIdHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierId" type="s:string" />
    <wsdl:part name="AffiliateId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersByAffiliateIdHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetUnshippedOrdersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetUnshippedOrdersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountryHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="IncludeList" type="s:string" />
    <wsdl:part name="ExcludeList" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountryHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySOAPHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="IncludeList" type="s:string" />
    <wsdl:part name="ExcludeList" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySOAPHttpGetOut">
    <wsdl:part name="Body" element="tns:Orders" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByStatusHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByStatusHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportAdvancedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportAdvancedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ResetOrdersForExportAdvancedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderConfirmationListXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ResetOrdersForExportAdvancedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditReturnsToExportHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditReturnsToExportHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderItemsASNExportedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ordersXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderItemsASNExportedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersExportedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ordersXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersExportedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersForRMAHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersForRMAHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderIDItemIDHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="ItemIDList" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderIDItemIDHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsAmazonHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsAmazonHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeAdvancedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeAdvancedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeByPageHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
    <wsdl:part name="pageNo" type="s:string" />
    <wsdl:part name="recsPerPage" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeByPageHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusAdvancedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusAdvancedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusByExternalIDsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ExternalOrderID" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusByExternalIDsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="ItemId" type="s:string" />
    <wsdl:part name="PartNumber" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusAdvancedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="ItemId" type="s:string" />
    <wsdl:part name="PartNumber" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="bSendEmail" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusAdvancedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusByExternalIDsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ExternalOrderID" type="s:string" />
    <wsdl:part name="LineItemNumber" type="s:string" />
    <wsdl:part name="PartNumber" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="bSendEmail" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusByExternalIDsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByLastOrderNumberHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="LastOrderNumber" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByLastOrderNumberHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerEmailHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="CustomerEmail" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerEmailHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerNameHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="CustomerName" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerNameHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ProcessPaymentHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ProcessPaymentHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="UpdateInventory" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="UpdateInventory" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="PaymentType" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentAdvancedHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentAdvancedHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitInStoreReturnsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitInStoreReturnsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderRMAsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderRMAsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByOrderNumberHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderNumber" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByOrderNumberHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByDateRangeHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByDateRangeHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ValidateNewOrdersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ValidateNewOrdersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="UpdatePurchaseOrdersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="UpdatePurchaseOrdersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="OrderNote" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSOAPHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="OrderNote" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSOAPHttpGetOut">
    <wsdl:part name="Body" element="tns:Response" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSOAPHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSOAPHttpGetOut">
    <wsdl:part name="Body" element="tns:OrderPOs" />
  </wsdl:message>
  <wsdl:message name="ConfirmPurchaseOrdersHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderPOConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmPurchaseOrdersHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderDetailsByOrderNumberHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderDetailsByOrderNumberHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderStatisticsHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderStatisticsHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="IssueShippingFeeCreditHttpGetIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="ShippingFeeAmount" type="s:string" />
    <wsdl:part name="CreditReason" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="IssueShippingFeeCreditHttpGetOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="UpdateItemStatusHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="UpdateItemStatusHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitReconciliationDataHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundJson" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitReconciliationDataHttpPostOut">
    <wsdl:part name="Body" element="tns:string" />
  </wsdl:message>
  <wsdl:message name="GetAmountToCaptureHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ExternalOrderID" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetAmountToCaptureHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="BalanceHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="CardNumber" type="s:string" />
    <wsdl:part name="Cvc" type="s:string" />
    <wsdl:part name="HolderName" type="s:string" />
    <wsdl:part name="ExpiryMonth" type="s:string" />
    <wsdl:part name="ExpiryYear" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="BalanceHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="UpdateAdditionalOrderInfoHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="UpdateAdditionalOrderInfoHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitTenderTypeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="XMLInbound" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitTenderTypeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderShippedListXML" type="s:string" />
    <wsdl:part name="CollectFunds" type="s:string" />
    <wsdl:part name="SendCustomerEmail" type="s:string" />
    <wsdl:part name="CCCustomerEmail" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmShippedOrderHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="CreditOrderSimpleHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="TransactionID" type="s:string" />
    <wsdl:part name="CreditAmount" type="s:string" />
    <wsdl:part name="CreditType" type="s:string" />
    <wsdl:part name="ReasonCode" type="s:string" />
    <wsdl:part name="Comments" type="s:string" />
  </wsdl:message>
  <wsdl:message name="CreditOrderSimpleHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_ReauthorizationHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="PayPalOrderID" type="s:string" />
    <wsdl:part name="Amount" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_ReauthorizationHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="PayPalOrderID" type="s:string" />
    <wsdl:part name="Amount" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureByOrderIdHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="Amount" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_CaptureByOrderIdHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="PayPal_VoidHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="PayPalOrderID" type="s:string" />
  </wsdl:message>
  <wsdl:message name="PayPal_VoidHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="CreditOrderDetailedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundCreditXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="CreditOrderDetailedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersAndAllItemsExportedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ordersXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersAndAllItemsExportedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderRMAHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderRMAHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditReturnsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderCreditConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditReturnsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderCreditConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderCreditsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderNumberHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderNumber" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderNumberHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderHeadersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderHeadersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersAdvancedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersAdvancedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersByAffiliateIdHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierId" type="s:string" />
    <wsdl:part name="AffiliateId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetShippedOrdersByAffiliateIdHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetUnshippedOrdersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetUnshippedOrdersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountryHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="IncludeList" type="s:string" />
    <wsdl:part name="ExcludeList" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountryHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySOAPHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="IncludeList" type="s:string" />
    <wsdl:part name="ExcludeList" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportByCountrySOAPHttpPostOut">
    <wsdl:part name="Body" element="tns:Orders" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByStatusHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByStatusHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="supplierIds" type="s:string" />
    <wsdl:part name="buyersRemorseMinutes" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportAdvancedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersToExportAdvancedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ResetOrdersForExportAdvancedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderConfirmationListXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ResetOrdersForExportAdvancedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditReturnsToExportHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditReturnsToExportHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderItemsASNExportedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ordersXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrderItemsASNExportedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersExportedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ordersXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmOrdersExportedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersForRMAHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersForRMAHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderIDItemIDHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="ItemIDList" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderByOrderIDItemIDHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsAmazonHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsAmazonHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderCreditsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeAdvancedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersByDateRangeAdvancedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeByPageHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
    <wsdl:part name="pageNo" type="s:string" />
    <wsdl:part name="recsPerPage" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByDateTimeRangeByPageHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusAdvancedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusAdvancedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusByExternalIDsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ExternalOrderID" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetOrderStatusByExternalIDsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="ItemId" type="s:string" />
    <wsdl:part name="PartNumber" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusAdvancedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderId" type="s:string" />
    <wsdl:part name="ItemId" type="s:string" />
    <wsdl:part name="PartNumber" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="bSendEmail" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusAdvancedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusByExternalIDsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ExternalOrderID" type="s:string" />
    <wsdl:part name="LineItemNumber" type="s:string" />
    <wsdl:part name="PartNumber" type="s:string" />
    <wsdl:part name="StatusId" type="s:string" />
    <wsdl:part name="NoteText" type="s:string" />
    <wsdl:part name="bSendEmail" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SetItemStatusByExternalIDsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByLastOrderNumberHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="LastOrderNumber" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByLastOrderNumberHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerEmailHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="CustomerEmail" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerEmailHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerNameHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="CustomerName" type="s:string" />
    <wsdl:part name="IncludeCustomerInfo" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrdersByCustomerNameHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ProcessPaymentHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ProcessPaymentHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="UpdateInventory" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="UpdateInventory" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="PaymentType" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentAdvancedHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitNewOrdersWithPaymentAdvancedHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitInStoreReturnsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitInStoreReturnsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderRMAsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderRMAsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByOrderNumberHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderNumber" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByOrderNumberHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByDateRangeHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="DateStart" type="s:string" />
    <wsdl:part name="DateEnd" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderNotesByDateRangeHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="ValidateNewOrdersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ValidateNewOrdersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="UpdatePurchaseOrdersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="InboundXML" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="UpdatePurchaseOrdersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="OrderNote" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSOAPHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="OrderNote" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="SubmitOrderNoteSOAPHttpPostOut">
    <wsdl:part name="Body" element="tns:Response" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSOAPHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetPurchaseOrdersSOAPHttpPostOut">
    <wsdl:part name="Body" element="tns:OrderPOs" />
  </wsdl:message>
  <wsdl:message name="ConfirmPurchaseOrdersHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderPOConfirmationListXML" type="s:string" />
  </wsdl:message>
  <wsdl:message name="ConfirmPurchaseOrdersHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderDetailsByOrderNumberHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderDetailsByOrderNumberHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="GetOrderStatisticsHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="GetOrderStatisticsHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:message name="IssueShippingFeeCreditHttpPostIn">
    <wsdl:part name="ClientName" type="s:string" />
    <wsdl:part name="Guid" type="s:string" />
    <wsdl:part name="OrderID" type="s:string" />
    <wsdl:part name="ShippingFeeAmount" type="s:string" />
    <wsdl:part name="CreditReason" type="s:string" />
    <wsdl:part name="ProcessingOptions" type="s:string" />
  </wsdl:message>
  <wsdl:message name="IssueShippingFeeCreditHttpPostOut">
    <wsdl:part name="Body" />
  </wsdl:message>
  <wsdl:portType name="OrderServiceSoap">
    <wsdl:operation name="UpdateItemStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Update order item statuses.</wsdl:documentation>
      <wsdl:input message="tns:UpdateItemStatusSoapIn" />
      <wsdl:output message="tns:UpdateItemStatusSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitReconciliationData">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing TransactionSequence, and processedDate information to be updated.</wsdl:documentation>
      <wsdl:input message="tns:SubmitReconciliationDataSoapIn" />
      <wsdl:output message="tns:SubmitReconciliationDataSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetAmountToCapture">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Retrieves the amount to be captured on an order. Can be filtered by supplier name and by specific items by providing part numbers and quantities requested.</wsdl:documentation>
      <wsdl:input message="tns:GetAmountToCaptureSoapIn" />
      <wsdl:output message="tns:GetAmountToCaptureSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="Balance">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Retrieves the balance amount for a given payment card.</wsdl:documentation>
      <wsdl:input message="tns:BalanceSoapIn" />
      <wsdl:output message="tns:BalanceSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="UpdateAdditionalOrderInfo">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing additional Info for order, item level which needs to be update into the system. </wsdl:documentation>
      <wsdl:input message="tns:UpdateAdditionalOrderInfoSoapIn" />
      <wsdl:output message="tns:UpdateAdditionalOrderInfoSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitTenderType">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing information to add a new TenderType. Requires TenderType collection.</wsdl:documentation>
      <wsdl:input message="tns:SubmitTenderTypeSoapIn" />
      <wsdl:output message="tns:SubmitTenderTypeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrder">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an Order to be Ship Confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmShippedOrderSoapIn" />
      <wsdl:output message="tns:ConfirmShippedOrderSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrderSOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an Order to be Ship Confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmShippedOrderSOAPSoapIn" />
      <wsdl:output message="tns:ConfirmShippedOrderSOAPSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="CreditOrderSimple">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be credited against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:CreditOrderSimpleSoapIn" />
      <wsdl:output message="tns:CreditOrderSimpleSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Reauthorization">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be reauthorized against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_ReauthorizationSoapIn" />
      <wsdl:output message="tns:PayPal_ReauthorizationSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Capture">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be captured against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_CaptureSoapIn" />
      <wsdl:output message="tns:PayPal_CaptureSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_CaptureByOrderId">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be captured against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_CaptureByOrderIdSoapIn" />
      <wsdl:output message="tns:PayPal_CaptureByOrderIdSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Void">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a PayPal authorization to be voided against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_VoidSoapIn" />
      <wsdl:output message="tns:PayPal_VoidSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="CreditOrderDetailed">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for crediting of items in an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:CreditOrderDetailedSoapIn" />
      <wsdl:output message="tns:CreditOrderDetailedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersAndAllItemsExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders and all items that were exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrdersAndAllItemsExportedSoapIn" />
      <wsdl:output message="tns:ConfirmOrdersAndAllItemsExportedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrder">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an Order to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderSoapIn" />
      <wsdl:output message="tns:ConfirmOrderSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderRMA">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an RMA-able Order Item to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderRMASoapIn" />
      <wsdl:output message="tns:ConfirmOrderRMASoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCreditReturns">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for Order Credits Returns to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderCreditReturnsSoapIn" />
      <wsdl:output message="tns:ConfirmOrderCreditReturnsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCredits">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a Order (Item) Credit to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderCreditsSoapIn" />
      <wsdl:output message="tns:ConfirmOrderCreditsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderByOrderNumberSoapIn" />
      <wsdl:output message="tns:GetOrderByOrderNumberSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderHeaders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderHeadersSoapIn" />
      <wsdl:output message="tns:GetOrderHeadersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items, for a specified supplier.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersSoapIn" />
      <wsdl:output message="tns:GetShippedOrdersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersAdvancedSoapIn" />
      <wsdl:output message="tns:GetShippedOrdersAdvancedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersByAffiliateId">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items, for a specified affiliate id, 50 at a time.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersByAffiliateIdSoapIn" />
      <wsdl:output message="tns:GetShippedOrdersByAffiliateIdSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetUnshippedOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have unshipped items, for a specified supplier.</wsdl:documentation>
      <wsdl:input message="tns:GetUnshippedOrdersSoapIn" />
      <wsdl:output message="tns:GetUnshippedOrdersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountry">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, for a specified supplier(s), and countries.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportByCountrySoapIn" />
      <wsdl:output message="tns:GetOrdersToExportByCountrySoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountrySOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns OrderCollection containing order information for orders to be exported, for a specified supplier(s), and countries.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportByCountrySOAPSoapIn" />
      <wsdl:output message="tns:GetOrdersToExportByCountrySOAPSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, including shipping and auth information, for a specified supplier(s).</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportSoapIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders by status</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByStatusSoapIn" />
      <wsdl:output message="tns:GetOrdersByStatusSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, for a specified supplier(s).</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportSoapIn" />
      <wsdl:output message="tns:GetOrdersToExportSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported. This method allows exporting of orders multiple times for multiple purposes.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportAdvancedSoapIn" />
      <wsdl:output message="tns:GetOrdersToExportAdvancedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ResetOrdersForExportAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an order to be re-exported.  Works in conjunction with the GetOrdersToExportAdvanced() method only.</wsdl:documentation>
      <wsdl:input message="tns:ResetOrdersForExportAdvancedSoapIn" />
      <wsdl:output message="tns:ResetOrdersForExportAdvancedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditReturnsToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders with credits to be exported.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditReturnsToExportSoapIn" />
      <wsdl:output message="tns:GetOrderCreditReturnsToExportSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderItemsASNExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders that were asn exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderItemsASNExportedSoapIn" />
      <wsdl:output message="tns:ConfirmOrderItemsASNExportedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders that were exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrdersExportedSoapIn" />
      <wsdl:output message="tns:ConfirmOrdersExportedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersForRMA">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be returned.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersForRMASoapIn" />
      <wsdl:output message="tns:GetOrdersForRMASoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderIDItemID">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderByOrderIDItemIDSoapIn" />
      <wsdl:output message="tns:GetOrderByOrderIDItemIDSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditsAmazon">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order credits for Amazon orders that have not been processed.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditsAmazonSoapIn" />
      <wsdl:output message="tns:GetOrderCreditsAmazonSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCredits">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order credits that have not been processed.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditsSoapIn" />
      <wsdl:output message="tns:GetOrderCreditsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateRangeSoapIn" />
      <wsdl:output message="tns:GetOrdersByDateRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateTimeRangeSoapIn" />
      <wsdl:output message="tns:GetOrdersByDateTimeRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, modified orders for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersByDateRangeSoapIn" />
      <wsdl:output message="tns:GetChangedOrdersByDateRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRangeAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, modified orders for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersByDateRangeAdvancedSoapIn" />
      <wsdl:output message="tns:GetChangedOrdersByDateRangeAdvancedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRangeByPage">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date AND time range. Max 1 hour range. Up to 25 records</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateTimeRangeByPageSoapIn" />
      <wsdl:output message="tns:GetOrdersByDateTimeRangeByPageSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for a specified date range. Max 60 day date range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportByDateRangeSoapIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportByDateRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportByDateTimeRangeSoapIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportByDateTimeRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for changed orders, for a specified date range. Max 60 day date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersWithTransactionShippingToExportByDateRangeSoapIn" />
      <wsdl:output message="tns:GetChangedOrdersWithTransactionShippingToExportByDateRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for modified orders, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeSoapIn" />
      <wsdl:output message="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusSoapIn" />
      <wsdl:output message="tns:SetOrderStatusSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note, has additional processing options</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusAdvancedSoapIn" />
      <wsdl:output message="tns:SetOrderStatusAdvancedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusByExternalIDs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note, has additional processing options</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusByExternalIDsSoapIn" />
      <wsdl:output message="tns:SetOrderStatusByExternalIDsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusSoapIn" />
      <wsdl:output message="tns:SetItemStatusSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note. Send an Email when the order cancelled</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusAdvancedSoapIn" />
      <wsdl:output message="tns:SetItemStatusAdvancedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusByExternalIDs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note. Send an Email when the order cancelled</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusByExternalIDsSoapIn" />
      <wsdl:output message="tns:SetItemStatusByExternalIDsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByLastOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, greater than the last order number specified.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByLastOrderNumberSoapIn" />
      <wsdl:output message="tns:GetOrdersByLastOrderNumberSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerEmail">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified customer's email.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByCustomerEmailSoapIn" />
      <wsdl:output message="tns:GetOrdersByCustomerEmailSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerName">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified customer's name.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByCustomerNameSoapIn" />
      <wsdl:output message="tns:GetOrdersByCustomerNameSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ProcessPayment">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order and item information in order to capture payment</wsdl:documentation>
      <wsdl:input message="tns:ProcessPaymentSoapIn" />
      <wsdl:output message="tns:ProcessPaymentSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. </wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersSoapIn" />
      <wsdl:output message="tns:SubmitNewOrdersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPayment">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. Internal Custom Processing, Manual Processing (no payment capture) or Authorize or Authorize &amp; Capture (payment capture) available as payment types.</wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersWithPaymentSoapIn" />
      <wsdl:output message="tns:SubmitNewOrdersWithPaymentSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPaymentAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. Internal Custom Processing, Manual Processing (no payment capture) or Authorize or Authorize &amp; Capture (payment capture) available as payment types.Similar functionality as SubmitNewOrdersWithPayment() with the addition of an extra parameter to allow configuration of processing options.  Returns XML containing order information information, for a specified order number.  XML will also contain a response section, containing success or error information.</wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersWithPaymentAdvancedSoapIn" />
      <wsdl:output message="tns:SubmitNewOrdersWithPaymentAdvancedSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitInStoreReturns">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information for store returns to be saved. </wsdl:documentation>
      <wsdl:input message="tns:SubmitInStoreReturnsSoapIn" />
      <wsdl:output message="tns:SubmitInStoreReturnsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderRMAs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information for RMAs to be generated. </wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderRMAsSoapIn" />
      <wsdl:output message="tns:SubmitOrderRMAsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns all order notes for a specific Order Number. </wsdl:documentation>
      <wsdl:input message="tns:GetOrderNotesByOrderNumberSoapIn" />
      <wsdl:output message="tns:GetOrderNotesByOrderNumberSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns all order notes for a given 7 day date range. Processing parameters are available.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderNotesByDateRangeSoapIn" />
      <wsdl:output message="tns:GetOrderNotesByDateRangeSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ValidateNewOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. This function validates the data being submitted and nothing else.</wsdl:documentation>
      <wsdl:input message="tns:ValidateNewOrdersSoapIn" />
      <wsdl:output message="tns:ValidateNewOrdersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="UpdatePurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing purchase order information to be updated.</wsdl:documentation>
      <wsdl:input message="tns:UpdatePurchaseOrdersSoapIn" />
      <wsdl:output message="tns:UpdatePurchaseOrdersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNote">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Submits an order note for a specified order id.</wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderNoteSoapIn" />
      <wsdl:output message="tns:SubmitOrderNoteSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNoteSOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Submits an order note for a specified order id.</wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderNoteSOAPSoapIn" />
      <wsdl:output message="tns:SubmitOrderNoteSOAPSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns un-exported purchase orders and associated data.  POStatus is a required processing option.</wsdl:documentation>
      <wsdl:input message="tns:GetPurchaseOrdersSoapIn" />
      <wsdl:output message="tns:GetPurchaseOrdersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrdersSOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns un-exported purchase orders and associated data.  POStatus is a required processing option.</wsdl:documentation>
      <wsdl:input message="tns:GetPurchaseOrdersSOAPSoapIn" />
      <wsdl:output message="tns:GetPurchaseOrdersSOAPSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmPurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a purchase order to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmPurchaseOrdersSoapIn" />
      <wsdl:output message="tns:ConfirmPurchaseOrdersSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderDetailsByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing detailed order information based on order number(s) and processing options provided.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderDetailsByOrderNumberSoapIn" />
      <wsdl:output message="tns:GetOrderDetailsByOrderNumberSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderStatistics">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns order statistics for a store. This will represent the order counts for items assigned to the store to fulfill and based on the order item status.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderStatisticsSoapIn" />
      <wsdl:output message="tns:GetOrderStatisticsSoapOut" />
    </wsdl:operation>
    <wsdl:operation name="IssueShippingFeeCredit">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Issues order shipping fee credit.</wsdl:documentation>
      <wsdl:input message="tns:IssueShippingFeeCreditSoapIn" />
      <wsdl:output message="tns:IssueShippingFeeCreditSoapOut" />
    </wsdl:operation>
  </wsdl:portType>
  <wsdl:portType name="OrderServiceHttpGet">
    <wsdl:operation name="UpdateItemStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Update order item statuses.</wsdl:documentation>
      <wsdl:input message="tns:UpdateItemStatusHttpGetIn" />
      <wsdl:output message="tns:UpdateItemStatusHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitReconciliationData">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing TransactionSequence, and processedDate information to be updated.</wsdl:documentation>
      <wsdl:input message="tns:SubmitReconciliationDataHttpGetIn" />
      <wsdl:output message="tns:SubmitReconciliationDataHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetAmountToCapture">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Retrieves the amount to be captured on an order. Can be filtered by supplier name and by specific items by providing part numbers and quantities requested.</wsdl:documentation>
      <wsdl:input message="tns:GetAmountToCaptureHttpGetIn" />
      <wsdl:output message="tns:GetAmountToCaptureHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="Balance">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Retrieves the balance amount for a given payment card.</wsdl:documentation>
      <wsdl:input message="tns:BalanceHttpGetIn" />
      <wsdl:output message="tns:BalanceHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="UpdateAdditionalOrderInfo">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing additional Info for order, item level which needs to be update into the system. </wsdl:documentation>
      <wsdl:input message="tns:UpdateAdditionalOrderInfoHttpGetIn" />
      <wsdl:output message="tns:UpdateAdditionalOrderInfoHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitTenderType">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing information to add a new TenderType. Requires TenderType collection.</wsdl:documentation>
      <wsdl:input message="tns:SubmitTenderTypeHttpGetIn" />
      <wsdl:output message="tns:SubmitTenderTypeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrder">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an Order to be Ship Confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmShippedOrderHttpGetIn" />
      <wsdl:output message="tns:ConfirmShippedOrderHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="CreditOrderSimple">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be credited against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:CreditOrderSimpleHttpGetIn" />
      <wsdl:output message="tns:CreditOrderSimpleHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Reauthorization">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be reauthorized against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_ReauthorizationHttpGetIn" />
      <wsdl:output message="tns:PayPal_ReauthorizationHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Capture">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be captured against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_CaptureHttpGetIn" />
      <wsdl:output message="tns:PayPal_CaptureHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_CaptureByOrderId">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be captured against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_CaptureByOrderIdHttpGetIn" />
      <wsdl:output message="tns:PayPal_CaptureByOrderIdHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Void">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a PayPal authorization to be voided against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_VoidHttpGetIn" />
      <wsdl:output message="tns:PayPal_VoidHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="CreditOrderDetailed">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for crediting of items in an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:CreditOrderDetailedHttpGetIn" />
      <wsdl:output message="tns:CreditOrderDetailedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersAndAllItemsExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders and all items that were exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrdersAndAllItemsExportedHttpGetIn" />
      <wsdl:output message="tns:ConfirmOrdersAndAllItemsExportedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrder">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an Order to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderHttpGetIn" />
      <wsdl:output message="tns:ConfirmOrderHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderRMA">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an RMA-able Order Item to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderRMAHttpGetIn" />
      <wsdl:output message="tns:ConfirmOrderRMAHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCreditReturns">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for Order Credits Returns to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderCreditReturnsHttpGetIn" />
      <wsdl:output message="tns:ConfirmOrderCreditReturnsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCredits">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a Order (Item) Credit to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderCreditsHttpGetIn" />
      <wsdl:output message="tns:ConfirmOrderCreditsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderByOrderNumberHttpGetIn" />
      <wsdl:output message="tns:GetOrderByOrderNumberHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderHeaders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderHeadersHttpGetIn" />
      <wsdl:output message="tns:GetOrderHeadersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items, for a specified supplier.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersHttpGetIn" />
      <wsdl:output message="tns:GetShippedOrdersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersAdvancedHttpGetIn" />
      <wsdl:output message="tns:GetShippedOrdersAdvancedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersByAffiliateId">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items, for a specified affiliate id, 50 at a time.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersByAffiliateIdHttpGetIn" />
      <wsdl:output message="tns:GetShippedOrdersByAffiliateIdHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetUnshippedOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have unshipped items, for a specified supplier.</wsdl:documentation>
      <wsdl:input message="tns:GetUnshippedOrdersHttpGetIn" />
      <wsdl:output message="tns:GetUnshippedOrdersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountry">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, for a specified supplier(s), and countries.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportByCountryHttpGetIn" />
      <wsdl:output message="tns:GetOrdersToExportByCountryHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountrySOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns OrderCollection containing order information for orders to be exported, for a specified supplier(s), and countries.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportByCountrySOAPHttpGetIn" />
      <wsdl:output message="tns:GetOrdersToExportByCountrySOAPHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, including shipping and auth information, for a specified supplier(s).</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportHttpGetIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders by status</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByStatusHttpGetIn" />
      <wsdl:output message="tns:GetOrdersByStatusHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, for a specified supplier(s).</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportHttpGetIn" />
      <wsdl:output message="tns:GetOrdersToExportHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported. This method allows exporting of orders multiple times for multiple purposes.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportAdvancedHttpGetIn" />
      <wsdl:output message="tns:GetOrdersToExportAdvancedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ResetOrdersForExportAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an order to be re-exported.  Works in conjunction with the GetOrdersToExportAdvanced() method only.</wsdl:documentation>
      <wsdl:input message="tns:ResetOrdersForExportAdvancedHttpGetIn" />
      <wsdl:output message="tns:ResetOrdersForExportAdvancedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditReturnsToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders with credits to be exported.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditReturnsToExportHttpGetIn" />
      <wsdl:output message="tns:GetOrderCreditReturnsToExportHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderItemsASNExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders that were asn exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderItemsASNExportedHttpGetIn" />
      <wsdl:output message="tns:ConfirmOrderItemsASNExportedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders that were exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrdersExportedHttpGetIn" />
      <wsdl:output message="tns:ConfirmOrdersExportedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersForRMA">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be returned.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersForRMAHttpGetIn" />
      <wsdl:output message="tns:GetOrdersForRMAHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderIDItemID">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderByOrderIDItemIDHttpGetIn" />
      <wsdl:output message="tns:GetOrderByOrderIDItemIDHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditsAmazon">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order credits for Amazon orders that have not been processed.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditsAmazonHttpGetIn" />
      <wsdl:output message="tns:GetOrderCreditsAmazonHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCredits">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order credits that have not been processed.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditsHttpGetIn" />
      <wsdl:output message="tns:GetOrderCreditsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateRangeHttpGetIn" />
      <wsdl:output message="tns:GetOrdersByDateRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateTimeRangeHttpGetIn" />
      <wsdl:output message="tns:GetOrdersByDateTimeRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, modified orders for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersByDateRangeHttpGetIn" />
      <wsdl:output message="tns:GetChangedOrdersByDateRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRangeAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, modified orders for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersByDateRangeAdvancedHttpGetIn" />
      <wsdl:output message="tns:GetChangedOrdersByDateRangeAdvancedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRangeByPage">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date AND time range. Max 1 hour range. Up to 25 records</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateTimeRangeByPageHttpGetIn" />
      <wsdl:output message="tns:GetOrdersByDateTimeRangeByPageHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for a specified date range. Max 60 day date range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportByDateRangeHttpGetIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportByDateRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for changed orders, for a specified date range. Max 60 day date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpGetIn" />
      <wsdl:output message="tns:GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for modified orders, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetIn" />
      <wsdl:output message="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusHttpGetIn" />
      <wsdl:output message="tns:SetOrderStatusHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note, has additional processing options</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusAdvancedHttpGetIn" />
      <wsdl:output message="tns:SetOrderStatusAdvancedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusByExternalIDs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note, has additional processing options</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusByExternalIDsHttpGetIn" />
      <wsdl:output message="tns:SetOrderStatusByExternalIDsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusHttpGetIn" />
      <wsdl:output message="tns:SetItemStatusHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note. Send an Email when the order cancelled</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusAdvancedHttpGetIn" />
      <wsdl:output message="tns:SetItemStatusAdvancedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusByExternalIDs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note. Send an Email when the order cancelled</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusByExternalIDsHttpGetIn" />
      <wsdl:output message="tns:SetItemStatusByExternalIDsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByLastOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, greater than the last order number specified.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByLastOrderNumberHttpGetIn" />
      <wsdl:output message="tns:GetOrdersByLastOrderNumberHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerEmail">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified customer's email.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByCustomerEmailHttpGetIn" />
      <wsdl:output message="tns:GetOrdersByCustomerEmailHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerName">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified customer's name.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByCustomerNameHttpGetIn" />
      <wsdl:output message="tns:GetOrdersByCustomerNameHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ProcessPayment">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order and item information in order to capture payment</wsdl:documentation>
      <wsdl:input message="tns:ProcessPaymentHttpGetIn" />
      <wsdl:output message="tns:ProcessPaymentHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. </wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersHttpGetIn" />
      <wsdl:output message="tns:SubmitNewOrdersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPayment">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. Internal Custom Processing, Manual Processing (no payment capture) or Authorize or Authorize &amp; Capture (payment capture) available as payment types.</wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersWithPaymentHttpGetIn" />
      <wsdl:output message="tns:SubmitNewOrdersWithPaymentHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPaymentAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. Internal Custom Processing, Manual Processing (no payment capture) or Authorize or Authorize &amp; Capture (payment capture) available as payment types.Similar functionality as SubmitNewOrdersWithPayment() with the addition of an extra parameter to allow configuration of processing options.  Returns XML containing order information information, for a specified order number.  XML will also contain a response section, containing success or error information.</wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersWithPaymentAdvancedHttpGetIn" />
      <wsdl:output message="tns:SubmitNewOrdersWithPaymentAdvancedHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitInStoreReturns">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information for store returns to be saved. </wsdl:documentation>
      <wsdl:input message="tns:SubmitInStoreReturnsHttpGetIn" />
      <wsdl:output message="tns:SubmitInStoreReturnsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderRMAs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information for RMAs to be generated. </wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderRMAsHttpGetIn" />
      <wsdl:output message="tns:SubmitOrderRMAsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns all order notes for a specific Order Number. </wsdl:documentation>
      <wsdl:input message="tns:GetOrderNotesByOrderNumberHttpGetIn" />
      <wsdl:output message="tns:GetOrderNotesByOrderNumberHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns all order notes for a given 7 day date range. Processing parameters are available.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderNotesByDateRangeHttpGetIn" />
      <wsdl:output message="tns:GetOrderNotesByDateRangeHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ValidateNewOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. This function validates the data being submitted and nothing else.</wsdl:documentation>
      <wsdl:input message="tns:ValidateNewOrdersHttpGetIn" />
      <wsdl:output message="tns:ValidateNewOrdersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="UpdatePurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing purchase order information to be updated.</wsdl:documentation>
      <wsdl:input message="tns:UpdatePurchaseOrdersHttpGetIn" />
      <wsdl:output message="tns:UpdatePurchaseOrdersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNote">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Submits an order note for a specified order id.</wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderNoteHttpGetIn" />
      <wsdl:output message="tns:SubmitOrderNoteHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNoteSOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Submits an order note for a specified order id.</wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderNoteSOAPHttpGetIn" />
      <wsdl:output message="tns:SubmitOrderNoteSOAPHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns un-exported purchase orders and associated data.  POStatus is a required processing option.</wsdl:documentation>
      <wsdl:input message="tns:GetPurchaseOrdersHttpGetIn" />
      <wsdl:output message="tns:GetPurchaseOrdersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrdersSOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns un-exported purchase orders and associated data.  POStatus is a required processing option.</wsdl:documentation>
      <wsdl:input message="tns:GetPurchaseOrdersSOAPHttpGetIn" />
      <wsdl:output message="tns:GetPurchaseOrdersSOAPHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmPurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a purchase order to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmPurchaseOrdersHttpGetIn" />
      <wsdl:output message="tns:ConfirmPurchaseOrdersHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderDetailsByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing detailed order information based on order number(s) and processing options provided.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderDetailsByOrderNumberHttpGetIn" />
      <wsdl:output message="tns:GetOrderDetailsByOrderNumberHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderStatistics">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns order statistics for a store. This will represent the order counts for items assigned to the store to fulfill and based on the order item status.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderStatisticsHttpGetIn" />
      <wsdl:output message="tns:GetOrderStatisticsHttpGetOut" />
    </wsdl:operation>
    <wsdl:operation name="IssueShippingFeeCredit">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Issues order shipping fee credit.</wsdl:documentation>
      <wsdl:input message="tns:IssueShippingFeeCreditHttpGetIn" />
      <wsdl:output message="tns:IssueShippingFeeCreditHttpGetOut" />
    </wsdl:operation>
  </wsdl:portType>
  <wsdl:portType name="OrderServiceHttpPost">
    <wsdl:operation name="UpdateItemStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Update order item statuses.</wsdl:documentation>
      <wsdl:input message="tns:UpdateItemStatusHttpPostIn" />
      <wsdl:output message="tns:UpdateItemStatusHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitReconciliationData">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing TransactionSequence, and processedDate information to be updated.</wsdl:documentation>
      <wsdl:input message="tns:SubmitReconciliationDataHttpPostIn" />
      <wsdl:output message="tns:SubmitReconciliationDataHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetAmountToCapture">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Retrieves the amount to be captured on an order. Can be filtered by supplier name and by specific items by providing part numbers and quantities requested.</wsdl:documentation>
      <wsdl:input message="tns:GetAmountToCaptureHttpPostIn" />
      <wsdl:output message="tns:GetAmountToCaptureHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="Balance">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Retrieves the balance amount for a given payment card.</wsdl:documentation>
      <wsdl:input message="tns:BalanceHttpPostIn" />
      <wsdl:output message="tns:BalanceHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="UpdateAdditionalOrderInfo">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing additional Info for order, item level which needs to be update into the system. </wsdl:documentation>
      <wsdl:input message="tns:UpdateAdditionalOrderInfoHttpPostIn" />
      <wsdl:output message="tns:UpdateAdditionalOrderInfoHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitTenderType">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing information to add a new TenderType. Requires TenderType collection.</wsdl:documentation>
      <wsdl:input message="tns:SubmitTenderTypeHttpPostIn" />
      <wsdl:output message="tns:SubmitTenderTypeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrder">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an Order to be Ship Confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmShippedOrderHttpPostIn" />
      <wsdl:output message="tns:ConfirmShippedOrderHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="CreditOrderSimple">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be credited against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:CreditOrderSimpleHttpPostIn" />
      <wsdl:output message="tns:CreditOrderSimpleHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Reauthorization">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be reauthorized against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_ReauthorizationHttpPostIn" />
      <wsdl:output message="tns:PayPal_ReauthorizationHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Capture">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be captured against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_CaptureHttpPostIn" />
      <wsdl:output message="tns:PayPal_CaptureHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_CaptureByOrderId">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a dollar amount to be captured against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_CaptureByOrderIdHttpPostIn" />
      <wsdl:output message="tns:PayPal_CaptureByOrderIdHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="PayPal_Void">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a PayPal authorization to be voided against an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:PayPal_VoidHttpPostIn" />
      <wsdl:output message="tns:PayPal_VoidHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="CreditOrderDetailed">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for crediting of items in an order and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:CreditOrderDetailedHttpPostIn" />
      <wsdl:output message="tns:CreditOrderDetailedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersAndAllItemsExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders and all items that were exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrdersAndAllItemsExportedHttpPostIn" />
      <wsdl:output message="tns:ConfirmOrdersAndAllItemsExportedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrder">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an Order to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderHttpPostIn" />
      <wsdl:output message="tns:ConfirmOrderHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderRMA">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an RMA-able Order Item to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderRMAHttpPostIn" />
      <wsdl:output message="tns:ConfirmOrderRMAHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCreditReturns">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for Order Credits Returns to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderCreditReturnsHttpPostIn" />
      <wsdl:output message="tns:ConfirmOrderCreditReturnsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCredits">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a Order (Item) Credit to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderCreditsHttpPostIn" />
      <wsdl:output message="tns:ConfirmOrderCreditsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderByOrderNumberHttpPostIn" />
      <wsdl:output message="tns:GetOrderByOrderNumberHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderHeaders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderHeadersHttpPostIn" />
      <wsdl:output message="tns:GetOrderHeadersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items, for a specified supplier.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersHttpPostIn" />
      <wsdl:output message="tns:GetShippedOrdersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersAdvancedHttpPostIn" />
      <wsdl:output message="tns:GetShippedOrdersAdvancedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersByAffiliateId">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have shipped items, for a specified affiliate id, 50 at a time.</wsdl:documentation>
      <wsdl:input message="tns:GetShippedOrdersByAffiliateIdHttpPostIn" />
      <wsdl:output message="tns:GetShippedOrdersByAffiliateIdHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetUnshippedOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders that have unshipped items, for a specified supplier.</wsdl:documentation>
      <wsdl:input message="tns:GetUnshippedOrdersHttpPostIn" />
      <wsdl:output message="tns:GetUnshippedOrdersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountry">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, for a specified supplier(s), and countries.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportByCountryHttpPostIn" />
      <wsdl:output message="tns:GetOrdersToExportByCountryHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountrySOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns OrderCollection containing order information for orders to be exported, for a specified supplier(s), and countries.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportByCountrySOAPHttpPostIn" />
      <wsdl:output message="tns:GetOrdersToExportByCountrySOAPHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, including shipping and auth information, for a specified supplier(s).</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportHttpPostIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders by status</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByStatusHttpPostIn" />
      <wsdl:output message="tns:GetOrdersByStatusHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported, for a specified supplier(s).</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportHttpPostIn" />
      <wsdl:output message="tns:GetOrdersToExportHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be exported. This method allows exporting of orders multiple times for multiple purposes.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersToExportAdvancedHttpPostIn" />
      <wsdl:output message="tns:GetOrdersToExportAdvancedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ResetOrdersForExportAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for an order to be re-exported.  Works in conjunction with the GetOrdersToExportAdvanced() method only.</wsdl:documentation>
      <wsdl:input message="tns:ResetOrdersForExportAdvancedHttpPostIn" />
      <wsdl:output message="tns:ResetOrdersForExportAdvancedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditReturnsToExport">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders with credits to be exported.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditReturnsToExportHttpPostIn" />
      <wsdl:output message="tns:GetOrderCreditReturnsToExportHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderItemsASNExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders that were asn exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrderItemsASNExportedHttpPostIn" />
      <wsdl:output message="tns:ConfirmOrderItemsASNExportedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersExported">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Confirms that orders that were exported were received OK</wsdl:documentation>
      <wsdl:input message="tns:ConfirmOrdersExportedHttpPostIn" />
      <wsdl:output message="tns:ConfirmOrdersExportedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersForRMA">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information for orders to be returned.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersForRMAHttpPostIn" />
      <wsdl:output message="tns:GetOrdersForRMAHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderIDItemID">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified order number.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderByOrderIDItemIDHttpPostIn" />
      <wsdl:output message="tns:GetOrderByOrderIDItemIDHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditsAmazon">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order credits for Amazon orders that have not been processed.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditsAmazonHttpPostIn" />
      <wsdl:output message="tns:GetOrderCreditsAmazonHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderCredits">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order credits that have not been processed.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderCreditsHttpPostIn" />
      <wsdl:output message="tns:GetOrderCreditsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateRangeHttpPostIn" />
      <wsdl:output message="tns:GetOrdersByDateRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateTimeRangeHttpPostIn" />
      <wsdl:output message="tns:GetOrdersByDateTimeRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, modified orders for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersByDateRangeHttpPostIn" />
      <wsdl:output message="tns:GetChangedOrdersByDateRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRangeAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, modified orders for a specified date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersByDateRangeAdvancedHttpPostIn" />
      <wsdl:output message="tns:GetChangedOrdersByDateRangeAdvancedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRangeByPage">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified date AND time range. Max 1 hour range. Up to 25 records</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByDateTimeRangeByPageHttpPostIn" />
      <wsdl:output message="tns:GetOrdersByDateTimeRangeByPageHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for a specified date range. Max 60 day date range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportByDateRangeHttpPostIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportByDateRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostIn" />
      <wsdl:output message="tns:GetOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for changed orders, for a specified date range. Max 60 day date range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpPostIn" />
      <wsdl:output message="tns:GetChangedOrdersWithTransactionShippingToExportByDateRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information, with additional transactional detail, for modified orders, for a specified date AND time range. Max 1 hour range.</wsdl:documentation>
      <wsdl:input message="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostIn" />
      <wsdl:output message="tns:GetChangedOrdersWithTransactionShippingToExportByDateTimeRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusHttpPostIn" />
      <wsdl:output message="tns:SetOrderStatusHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note, has additional processing options</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusAdvancedHttpPostIn" />
      <wsdl:output message="tns:SetOrderStatusAdvancedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusByExternalIDs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note, has additional processing options</wsdl:documentation>
      <wsdl:input message="tns:SetOrderStatusByExternalIDsHttpPostIn" />
      <wsdl:output message="tns:SetOrderStatusByExternalIDsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatus">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusHttpPostIn" />
      <wsdl:output message="tns:SetItemStatusHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note. Send an Email when the order cancelled</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusAdvancedHttpPostIn" />
      <wsdl:output message="tns:SetItemStatusAdvancedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusByExternalIDs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Sets the order status, and optionally write a note. Send an Email when the order cancelled</wsdl:documentation>
      <wsdl:input message="tns:SetItemStatusByExternalIDsHttpPostIn" />
      <wsdl:output message="tns:SetItemStatusByExternalIDsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByLastOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, greater than the last order number specified.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByLastOrderNumberHttpPostIn" />
      <wsdl:output message="tns:GetOrdersByLastOrderNumberHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerEmail">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified customer's email.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByCustomerEmailHttpPostIn" />
      <wsdl:output message="tns:GetOrdersByCustomerEmailHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerName">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing order information information, for a specified customer's name.</wsdl:documentation>
      <wsdl:input message="tns:GetOrdersByCustomerNameHttpPostIn" />
      <wsdl:output message="tns:GetOrdersByCustomerNameHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ProcessPayment">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order and item information in order to capture payment</wsdl:documentation>
      <wsdl:input message="tns:ProcessPaymentHttpPostIn" />
      <wsdl:output message="tns:ProcessPaymentHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. </wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersHttpPostIn" />
      <wsdl:output message="tns:SubmitNewOrdersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPayment">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. Internal Custom Processing, Manual Processing (no payment capture) or Authorize or Authorize &amp; Capture (payment capture) available as payment types.</wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersWithPaymentHttpPostIn" />
      <wsdl:output message="tns:SubmitNewOrdersWithPaymentHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPaymentAdvanced">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. Internal Custom Processing, Manual Processing (no payment capture) or Authorize or Authorize &amp; Capture (payment capture) available as payment types.Similar functionality as SubmitNewOrdersWithPayment() with the addition of an extra parameter to allow configuration of processing options.  Returns XML containing order information information, for a specified order number.  XML will also contain a response section, containing success or error information.</wsdl:documentation>
      <wsdl:input message="tns:SubmitNewOrdersWithPaymentAdvancedHttpPostIn" />
      <wsdl:output message="tns:SubmitNewOrdersWithPaymentAdvancedHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitInStoreReturns">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information for store returns to be saved. </wsdl:documentation>
      <wsdl:input message="tns:SubmitInStoreReturnsHttpPostIn" />
      <wsdl:output message="tns:SubmitInStoreReturnsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderRMAs">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information for RMAs to be generated. </wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderRMAsHttpPostIn" />
      <wsdl:output message="tns:SubmitOrderRMAsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns all order notes for a specific Order Number. </wsdl:documentation>
      <wsdl:input message="tns:GetOrderNotesByOrderNumberHttpPostIn" />
      <wsdl:output message="tns:GetOrderNotesByOrderNumberHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByDateRange">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns all order notes for a given 7 day date range. Processing parameters are available.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderNotesByDateRangeHttpPostIn" />
      <wsdl:output message="tns:GetOrderNotesByDateRangeHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ValidateNewOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing order, item, and customer information to be inserted into the system. This function validates the data being submitted and nothing else.</wsdl:documentation>
      <wsdl:input message="tns:ValidateNewOrdersHttpPostIn" />
      <wsdl:output message="tns:ValidateNewOrdersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="UpdatePurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Accepts XML containing purchase order information to be updated.</wsdl:documentation>
      <wsdl:input message="tns:UpdatePurchaseOrdersHttpPostIn" />
      <wsdl:output message="tns:UpdatePurchaseOrdersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNote">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Submits an order note for a specified order id.</wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderNoteHttpPostIn" />
      <wsdl:output message="tns:SubmitOrderNoteHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNoteSOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Submits an order note for a specified order id.</wsdl:documentation>
      <wsdl:input message="tns:SubmitOrderNoteSOAPHttpPostIn" />
      <wsdl:output message="tns:SubmitOrderNoteSOAPHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns un-exported purchase orders and associated data.  POStatus is a required processing option.</wsdl:documentation>
      <wsdl:input message="tns:GetPurchaseOrdersHttpPostIn" />
      <wsdl:output message="tns:GetPurchaseOrdersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrdersSOAP">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns un-exported purchase orders and associated data.  POStatus is a required processing option.</wsdl:documentation>
      <wsdl:input message="tns:GetPurchaseOrdersSOAPHttpPostIn" />
      <wsdl:output message="tns:GetPurchaseOrdersSOAPHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="ConfirmPurchaseOrders">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Allows for a purchase order to be confirmed, and returns XML containing result information.</wsdl:documentation>
      <wsdl:input message="tns:ConfirmPurchaseOrdersHttpPostIn" />
      <wsdl:output message="tns:ConfirmPurchaseOrdersHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderDetailsByOrderNumber">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns XML containing detailed order information based on order number(s) and processing options provided.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderDetailsByOrderNumberHttpPostIn" />
      <wsdl:output message="tns:GetOrderDetailsByOrderNumberHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="GetOrderStatistics">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Returns order statistics for a store. This will represent the order counts for items assigned to the store to fulfill and based on the order item status.</wsdl:documentation>
      <wsdl:input message="tns:GetOrderStatisticsHttpPostIn" />
      <wsdl:output message="tns:GetOrderStatisticsHttpPostOut" />
    </wsdl:operation>
    <wsdl:operation name="IssueShippingFeeCredit">
      <wsdl:documentation xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/">Issues order shipping fee credit.</wsdl:documentation>
      <wsdl:input message="tns:IssueShippingFeeCreditHttpPostIn" />
      <wsdl:output message="tns:IssueShippingFeeCreditHttpPostOut" />
    </wsdl:operation>
  </wsdl:portType>
  <wsdl:binding name="OrderServiceSoap" type="tns:OrderServiceSoap">
    <soap:binding transport="http://schemas.xmlsoap.org/soap/http" />
    <wsdl:operation name="UpdateItemStatus">
      <soap:operation soapAction="http://api.shopvisible.com/UpdateItemStatus" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitReconciliationData">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitReconciliationData" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetAmountToCapture">
      <soap:operation soapAction="http://api.shopvisible.com/GetAmountToCapture" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="Balance">
      <soap:operation soapAction="http://api.shopvisible.com/Balance" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdateAdditionalOrderInfo">
      <soap:operation soapAction="http://api.shopvisible.com/UpdateAdditionalOrderInfo" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitTenderType">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitTenderType" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrder">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmShippedOrder" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrderSOAP">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmShippedOrderSOAP" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderSimple">
      <soap:operation soapAction="http://api.shopvisible.com/CreditOrderSimple" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Reauthorization">
      <soap:operation soapAction="http://api.shopvisible.com/PayPal_Reauthorization" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Capture">
      <soap:operation soapAction="http://api.shopvisible.com/PayPal_Capture" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_CaptureByOrderId">
      <soap:operation soapAction="http://api.shopvisible.com/PayPal_CaptureByOrderId" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Void">
      <soap:operation soapAction="http://api.shopvisible.com/PayPal_Void" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderDetailed">
      <soap:operation soapAction="http://api.shopvisible.com/CreditOrderDetailed" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersAndAllItemsExported">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmOrdersAndAllItemsExported" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrder">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmOrder" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderRMA">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmOrderRMA" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCreditReturns">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmOrderCreditReturns" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCredits">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmOrderCredits" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderNumber">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderByOrderNumber" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderHeaders">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderHeaders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrders">
      <soap:operation soapAction="http://api.shopvisible.com/GetShippedOrders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersAdvanced">
      <soap:operation soapAction="http://api.shopvisible.com/GetShippedOrdersAdvanced" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersByAffiliateId">
      <soap:operation soapAction="http://api.shopvisible.com/GetShippedOrdersByAffiliateId" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetUnshippedOrders">
      <soap:operation soapAction="http://api.shopvisible.com/GetUnshippedOrders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountry">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersToExportByCountry" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountrySOAP">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersToExportByCountrySOAP" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExport">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersWithTransactionShippingToExport" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByStatus">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersByStatus" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExport">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersToExport" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportAdvanced">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersToExportAdvanced" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ResetOrdersForExportAdvanced">
      <soap:operation soapAction="http://api.shopvisible.com/ResetOrdersForExportAdvanced" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditReturnsToExport">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderCreditReturnsToExport" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderItemsASNExported">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmOrderItemsASNExported" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersExported">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmOrdersExported" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersForRMA">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersForRMA" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderIDItemID">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderByOrderIDItemID" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditsAmazon">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderCreditsAmazon" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCredits">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderCredits" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersByDateRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersByDateTimeRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetChangedOrdersByDateRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRangeAdvanced">
      <soap:operation soapAction="http://api.shopvisible.com/GetChangedOrdersByDateRangeAdvanced" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRangeByPage">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersByDateTimeRangeByPage" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersWithTransactionShippingToExportByDateRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersWithTransactionShippingToExportByDateTimeRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetChangedOrdersWithTransactionShippingToExportByDateRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetChangedOrdersWithTransactionShippingToExportByDateTimeRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatus">
      <soap:operation soapAction="http://api.shopvisible.com/SetOrderStatus" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusAdvanced">
      <soap:operation soapAction="http://api.shopvisible.com/SetOrderStatusAdvanced" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusByExternalIDs">
      <soap:operation soapAction="http://api.shopvisible.com/SetOrderStatusByExternalIDs" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatus">
      <soap:operation soapAction="http://api.shopvisible.com/SetItemStatus" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusAdvanced">
      <soap:operation soapAction="http://api.shopvisible.com/SetItemStatusAdvanced" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusByExternalIDs">
      <soap:operation soapAction="http://api.shopvisible.com/SetItemStatusByExternalIDs" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByLastOrderNumber">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersByLastOrderNumber" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerEmail">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersByCustomerEmail" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerName">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrdersByCustomerName" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ProcessPayment">
      <soap:operation soapAction="http://api.shopvisible.com/ProcessPayment" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrders">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitNewOrders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPayment">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitNewOrdersWithPayment" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPaymentAdvanced">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitNewOrdersWithPaymentAdvanced" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitInStoreReturns">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitInStoreReturns" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderRMAs">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitOrderRMAs" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByOrderNumber">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderNotesByOrderNumber" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByDateRange">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderNotesByDateRange" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ValidateNewOrders">
      <soap:operation soapAction="http://api.shopvisible.com/ValidateNewOrders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdatePurchaseOrders">
      <soap:operation soapAction="http://api.shopvisible.com/UpdatePurchaseOrders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNote">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitOrderNote" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNoteSOAP">
      <soap:operation soapAction="http://api.shopvisible.com/SubmitOrderNoteSOAP" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrders">
      <soap:operation soapAction="http://api.shopvisible.com/GetPurchaseOrders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrdersSOAP">
      <soap:operation soapAction="http://api.shopvisible.com/GetPurchaseOrdersSOAP" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmPurchaseOrders">
      <soap:operation soapAction="http://api.shopvisible.com/ConfirmPurchaseOrders" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderDetailsByOrderNumber">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderDetailsByOrderNumber" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderStatistics">
      <soap:operation soapAction="http://api.shopvisible.com/GetOrderStatistics" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="IssueShippingFeeCredit">
      <soap:operation soapAction="http://api.shopvisible.com/IssueShippingFeeCredit" style="document" />
      <wsdl:input>
        <soap:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
  </wsdl:binding>
  <wsdl:binding name="OrderServiceSoap12" type="tns:OrderServiceSoap">
    <soap12:binding transport="http://schemas.xmlsoap.org/soap/http" />
    <wsdl:operation name="UpdateItemStatus">
      <soap12:operation soapAction="http://api.shopvisible.com/UpdateItemStatus" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitReconciliationData">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitReconciliationData" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetAmountToCapture">
      <soap12:operation soapAction="http://api.shopvisible.com/GetAmountToCapture" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="Balance">
      <soap12:operation soapAction="http://api.shopvisible.com/Balance" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdateAdditionalOrderInfo">
      <soap12:operation soapAction="http://api.shopvisible.com/UpdateAdditionalOrderInfo" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitTenderType">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitTenderType" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrder">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmShippedOrder" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrderSOAP">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmShippedOrderSOAP" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderSimple">
      <soap12:operation soapAction="http://api.shopvisible.com/CreditOrderSimple" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Reauthorization">
      <soap12:operation soapAction="http://api.shopvisible.com/PayPal_Reauthorization" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Capture">
      <soap12:operation soapAction="http://api.shopvisible.com/PayPal_Capture" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_CaptureByOrderId">
      <soap12:operation soapAction="http://api.shopvisible.com/PayPal_CaptureByOrderId" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Void">
      <soap12:operation soapAction="http://api.shopvisible.com/PayPal_Void" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderDetailed">
      <soap12:operation soapAction="http://api.shopvisible.com/CreditOrderDetailed" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersAndAllItemsExported">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmOrdersAndAllItemsExported" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrder">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmOrder" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderRMA">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmOrderRMA" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCreditReturns">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmOrderCreditReturns" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCredits">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmOrderCredits" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderNumber">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderByOrderNumber" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderHeaders">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderHeaders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrders">
      <soap12:operation soapAction="http://api.shopvisible.com/GetShippedOrders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersAdvanced">
      <soap12:operation soapAction="http://api.shopvisible.com/GetShippedOrdersAdvanced" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersByAffiliateId">
      <soap12:operation soapAction="http://api.shopvisible.com/GetShippedOrdersByAffiliateId" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetUnshippedOrders">
      <soap12:operation soapAction="http://api.shopvisible.com/GetUnshippedOrders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountry">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersToExportByCountry" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountrySOAP">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersToExportByCountrySOAP" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExport">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersWithTransactionShippingToExport" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByStatus">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersByStatus" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExport">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersToExport" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportAdvanced">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersToExportAdvanced" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ResetOrdersForExportAdvanced">
      <soap12:operation soapAction="http://api.shopvisible.com/ResetOrdersForExportAdvanced" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditReturnsToExport">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderCreditReturnsToExport" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderItemsASNExported">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmOrderItemsASNExported" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersExported">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmOrdersExported" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersForRMA">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersForRMA" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderIDItemID">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderByOrderIDItemID" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditsAmazon">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderCreditsAmazon" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCredits">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderCredits" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersByDateRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersByDateTimeRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetChangedOrdersByDateRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRangeAdvanced">
      <soap12:operation soapAction="http://api.shopvisible.com/GetChangedOrdersByDateRangeAdvanced" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRangeByPage">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersByDateTimeRangeByPage" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersWithTransactionShippingToExportByDateRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersWithTransactionShippingToExportByDateTimeRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetChangedOrdersWithTransactionShippingToExportByDateRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetChangedOrdersWithTransactionShippingToExportByDateTimeRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatus">
      <soap12:operation soapAction="http://api.shopvisible.com/SetOrderStatus" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusAdvanced">
      <soap12:operation soapAction="http://api.shopvisible.com/SetOrderStatusAdvanced" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusByExternalIDs">
      <soap12:operation soapAction="http://api.shopvisible.com/SetOrderStatusByExternalIDs" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatus">
      <soap12:operation soapAction="http://api.shopvisible.com/SetItemStatus" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusAdvanced">
      <soap12:operation soapAction="http://api.shopvisible.com/SetItemStatusAdvanced" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusByExternalIDs">
      <soap12:operation soapAction="http://api.shopvisible.com/SetItemStatusByExternalIDs" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByLastOrderNumber">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersByLastOrderNumber" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerEmail">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersByCustomerEmail" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerName">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrdersByCustomerName" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ProcessPayment">
      <soap12:operation soapAction="http://api.shopvisible.com/ProcessPayment" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrders">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitNewOrders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPayment">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitNewOrdersWithPayment" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPaymentAdvanced">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitNewOrdersWithPaymentAdvanced" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitInStoreReturns">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitInStoreReturns" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderRMAs">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitOrderRMAs" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByOrderNumber">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderNotesByOrderNumber" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByDateRange">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderNotesByDateRange" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ValidateNewOrders">
      <soap12:operation soapAction="http://api.shopvisible.com/ValidateNewOrders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdatePurchaseOrders">
      <soap12:operation soapAction="http://api.shopvisible.com/UpdatePurchaseOrders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNote">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitOrderNote" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNoteSOAP">
      <soap12:operation soapAction="http://api.shopvisible.com/SubmitOrderNoteSOAP" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrders">
      <soap12:operation soapAction="http://api.shopvisible.com/GetPurchaseOrders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrdersSOAP">
      <soap12:operation soapAction="http://api.shopvisible.com/GetPurchaseOrdersSOAP" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmPurchaseOrders">
      <soap12:operation soapAction="http://api.shopvisible.com/ConfirmPurchaseOrders" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderDetailsByOrderNumber">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderDetailsByOrderNumber" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderStatistics">
      <soap12:operation soapAction="http://api.shopvisible.com/GetOrderStatistics" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="IssueShippingFeeCredit">
      <soap12:operation soapAction="http://api.shopvisible.com/IssueShippingFeeCredit" style="document" />
      <wsdl:input>
        <soap12:body use="literal" />
      </wsdl:input>
      <wsdl:output>
        <soap12:body use="literal" />
      </wsdl:output>
    </wsdl:operation>
  </wsdl:binding>
  <wsdl:binding name="OrderServiceHttpGet" type="tns:OrderServiceHttpGet">
    <http:binding verb="GET" />
    <wsdl:operation name="UpdateItemStatus">
      <http:operation location="/UpdateItemStatus" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitReconciliationData">
      <http:operation location="/SubmitReconciliationData" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetAmountToCapture">
      <http:operation location="/GetAmountToCapture" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="Balance">
      <http:operation location="/Balance" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdateAdditionalOrderInfo">
      <http:operation location="/UpdateAdditionalOrderInfo" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitTenderType">
      <http:operation location="/SubmitTenderType" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrder">
      <http:operation location="/ConfirmShippedOrder" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderSimple">
      <http:operation location="/CreditOrderSimple" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Reauthorization">
      <http:operation location="/PayPal_Reauthorization" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Capture">
      <http:operation location="/PayPal_Capture" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_CaptureByOrderId">
      <http:operation location="/PayPal_CaptureByOrderId" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Void">
      <http:operation location="/PayPal_Void" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderDetailed">
      <http:operation location="/CreditOrderDetailed" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersAndAllItemsExported">
      <http:operation location="/ConfirmOrdersAndAllItemsExported" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrder">
      <http:operation location="/ConfirmOrder" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderRMA">
      <http:operation location="/ConfirmOrderRMA" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCreditReturns">
      <http:operation location="/ConfirmOrderCreditReturns" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCredits">
      <http:operation location="/ConfirmOrderCredits" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderNumber">
      <http:operation location="/GetOrderByOrderNumber" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderHeaders">
      <http:operation location="/GetOrderHeaders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrders">
      <http:operation location="/GetShippedOrders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersAdvanced">
      <http:operation location="/GetShippedOrdersAdvanced" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersByAffiliateId">
      <http:operation location="/GetShippedOrdersByAffiliateId" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetUnshippedOrders">
      <http:operation location="/GetUnshippedOrders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountry">
      <http:operation location="/GetOrdersToExportByCountry" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountrySOAP">
      <http:operation location="/GetOrdersToExportByCountrySOAP" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExport">
      <http:operation location="/GetOrdersWithTransactionShippingToExport" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByStatus">
      <http:operation location="/GetOrdersByStatus" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExport">
      <http:operation location="/GetOrdersToExport" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportAdvanced">
      <http:operation location="/GetOrdersToExportAdvanced" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ResetOrdersForExportAdvanced">
      <http:operation location="/ResetOrdersForExportAdvanced" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditReturnsToExport">
      <http:operation location="/GetOrderCreditReturnsToExport" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderItemsASNExported">
      <http:operation location="/ConfirmOrderItemsASNExported" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersExported">
      <http:operation location="/ConfirmOrdersExported" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersForRMA">
      <http:operation location="/GetOrdersForRMA" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderIDItemID">
      <http:operation location="/GetOrderByOrderIDItemID" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditsAmazon">
      <http:operation location="/GetOrderCreditsAmazon" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCredits">
      <http:operation location="/GetOrderCredits" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateRange">
      <http:operation location="/GetOrdersByDateRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRange">
      <http:operation location="/GetOrdersByDateTimeRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRange">
      <http:operation location="/GetChangedOrdersByDateRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRangeAdvanced">
      <http:operation location="/GetChangedOrdersByDateRangeAdvanced" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRangeByPage">
      <http:operation location="/GetOrdersByDateTimeRangeByPage" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateRange">
      <http:operation location="/GetOrdersWithTransactionShippingToExportByDateRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
      <http:operation location="/GetOrdersWithTransactionShippingToExportByDateTimeRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
      <http:operation location="/GetChangedOrdersWithTransactionShippingToExportByDateRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
      <http:operation location="/GetChangedOrdersWithTransactionShippingToExportByDateTimeRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatus">
      <http:operation location="/SetOrderStatus" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusAdvanced">
      <http:operation location="/SetOrderStatusAdvanced" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusByExternalIDs">
      <http:operation location="/SetOrderStatusByExternalIDs" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatus">
      <http:operation location="/SetItemStatus" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusAdvanced">
      <http:operation location="/SetItemStatusAdvanced" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusByExternalIDs">
      <http:operation location="/SetItemStatusByExternalIDs" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByLastOrderNumber">
      <http:operation location="/GetOrdersByLastOrderNumber" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerEmail">
      <http:operation location="/GetOrdersByCustomerEmail" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerName">
      <http:operation location="/GetOrdersByCustomerName" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ProcessPayment">
      <http:operation location="/ProcessPayment" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrders">
      <http:operation location="/SubmitNewOrders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPayment">
      <http:operation location="/SubmitNewOrdersWithPayment" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPaymentAdvanced">
      <http:operation location="/SubmitNewOrdersWithPaymentAdvanced" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitInStoreReturns">
      <http:operation location="/SubmitInStoreReturns" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderRMAs">
      <http:operation location="/SubmitOrderRMAs" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByOrderNumber">
      <http:operation location="/GetOrderNotesByOrderNumber" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByDateRange">
      <http:operation location="/GetOrderNotesByDateRange" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ValidateNewOrders">
      <http:operation location="/ValidateNewOrders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdatePurchaseOrders">
      <http:operation location="/UpdatePurchaseOrders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNote">
      <http:operation location="/SubmitOrderNote" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNoteSOAP">
      <http:operation location="/SubmitOrderNoteSOAP" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrders">
      <http:operation location="/GetPurchaseOrders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrdersSOAP">
      <http:operation location="/GetPurchaseOrdersSOAP" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmPurchaseOrders">
      <http:operation location="/ConfirmPurchaseOrders" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderDetailsByOrderNumber">
      <http:operation location="/GetOrderDetailsByOrderNumber" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderStatistics">
      <http:operation location="/GetOrderStatistics" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="IssueShippingFeeCredit">
      <http:operation location="/IssueShippingFeeCredit" />
      <wsdl:input>
        <http:urlEncoded />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
  </wsdl:binding>
  <wsdl:binding name="OrderServiceHttpPost" type="tns:OrderServiceHttpPost">
    <http:binding verb="POST" />
    <wsdl:operation name="UpdateItemStatus">
      <http:operation location="/UpdateItemStatus" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitReconciliationData">
      <http:operation location="/SubmitReconciliationData" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetAmountToCapture">
      <http:operation location="/GetAmountToCapture" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="Balance">
      <http:operation location="/Balance" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdateAdditionalOrderInfo">
      <http:operation location="/UpdateAdditionalOrderInfo" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitTenderType">
      <http:operation location="/SubmitTenderType" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmShippedOrder">
      <http:operation location="/ConfirmShippedOrder" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderSimple">
      <http:operation location="/CreditOrderSimple" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Reauthorization">
      <http:operation location="/PayPal_Reauthorization" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Capture">
      <http:operation location="/PayPal_Capture" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_CaptureByOrderId">
      <http:operation location="/PayPal_CaptureByOrderId" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="PayPal_Void">
      <http:operation location="/PayPal_Void" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="CreditOrderDetailed">
      <http:operation location="/CreditOrderDetailed" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersAndAllItemsExported">
      <http:operation location="/ConfirmOrdersAndAllItemsExported" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrder">
      <http:operation location="/ConfirmOrder" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderRMA">
      <http:operation location="/ConfirmOrderRMA" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCreditReturns">
      <http:operation location="/ConfirmOrderCreditReturns" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderCredits">
      <http:operation location="/ConfirmOrderCredits" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderNumber">
      <http:operation location="/GetOrderByOrderNumber" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderHeaders">
      <http:operation location="/GetOrderHeaders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrders">
      <http:operation location="/GetShippedOrders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersAdvanced">
      <http:operation location="/GetShippedOrdersAdvanced" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetShippedOrdersByAffiliateId">
      <http:operation location="/GetShippedOrdersByAffiliateId" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetUnshippedOrders">
      <http:operation location="/GetUnshippedOrders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountry">
      <http:operation location="/GetOrdersToExportByCountry" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportByCountrySOAP">
      <http:operation location="/GetOrdersToExportByCountrySOAP" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExport">
      <http:operation location="/GetOrdersWithTransactionShippingToExport" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByStatus">
      <http:operation location="/GetOrdersByStatus" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExport">
      <http:operation location="/GetOrdersToExport" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersToExportAdvanced">
      <http:operation location="/GetOrdersToExportAdvanced" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ResetOrdersForExportAdvanced">
      <http:operation location="/ResetOrdersForExportAdvanced" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditReturnsToExport">
      <http:operation location="/GetOrderCreditReturnsToExport" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrderItemsASNExported">
      <http:operation location="/ConfirmOrderItemsASNExported" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmOrdersExported">
      <http:operation location="/ConfirmOrdersExported" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersForRMA">
      <http:operation location="/GetOrdersForRMA" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderByOrderIDItemID">
      <http:operation location="/GetOrderByOrderIDItemID" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCreditsAmazon">
      <http:operation location="/GetOrderCreditsAmazon" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderCredits">
      <http:operation location="/GetOrderCredits" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateRange">
      <http:operation location="/GetOrdersByDateRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRange">
      <http:operation location="/GetOrdersByDateTimeRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRange">
      <http:operation location="/GetChangedOrdersByDateRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersByDateRangeAdvanced">
      <http:operation location="/GetChangedOrdersByDateRangeAdvanced" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByDateTimeRangeByPage">
      <http:operation location="/GetOrdersByDateTimeRangeByPage" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateRange">
      <http:operation location="/GetOrdersWithTransactionShippingToExportByDateRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersWithTransactionShippingToExportByDateTimeRange">
      <http:operation location="/GetOrdersWithTransactionShippingToExportByDateTimeRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateRange">
      <http:operation location="/GetChangedOrdersWithTransactionShippingToExportByDateRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetChangedOrdersWithTransactionShippingToExportByDateTimeRange">
      <http:operation location="/GetChangedOrdersWithTransactionShippingToExportByDateTimeRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatus">
      <http:operation location="/SetOrderStatus" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusAdvanced">
      <http:operation location="/SetOrderStatusAdvanced" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetOrderStatusByExternalIDs">
      <http:operation location="/SetOrderStatusByExternalIDs" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatus">
      <http:operation location="/SetItemStatus" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusAdvanced">
      <http:operation location="/SetItemStatusAdvanced" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SetItemStatusByExternalIDs">
      <http:operation location="/SetItemStatusByExternalIDs" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByLastOrderNumber">
      <http:operation location="/GetOrdersByLastOrderNumber" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerEmail">
      <http:operation location="/GetOrdersByCustomerEmail" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrdersByCustomerName">
      <http:operation location="/GetOrdersByCustomerName" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ProcessPayment">
      <http:operation location="/ProcessPayment" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrders">
      <http:operation location="/SubmitNewOrders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPayment">
      <http:operation location="/SubmitNewOrdersWithPayment" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitNewOrdersWithPaymentAdvanced">
      <http:operation location="/SubmitNewOrdersWithPaymentAdvanced" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitInStoreReturns">
      <http:operation location="/SubmitInStoreReturns" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderRMAs">
      <http:operation location="/SubmitOrderRMAs" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByOrderNumber">
      <http:operation location="/GetOrderNotesByOrderNumber" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderNotesByDateRange">
      <http:operation location="/GetOrderNotesByDateRange" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ValidateNewOrders">
      <http:operation location="/ValidateNewOrders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="UpdatePurchaseOrders">
      <http:operation location="/UpdatePurchaseOrders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNote">
      <http:operation location="/SubmitOrderNote" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="SubmitOrderNoteSOAP">
      <http:operation location="/SubmitOrderNoteSOAP" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrders">
      <http:operation location="/GetPurchaseOrders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetPurchaseOrdersSOAP">
      <http:operation location="/GetPurchaseOrdersSOAP" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:mimeXml part="Body" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="ConfirmPurchaseOrders">
      <http:operation location="/ConfirmPurchaseOrders" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderDetailsByOrderNumber">
      <http:operation location="/GetOrderDetailsByOrderNumber" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="GetOrderStatistics">
      <http:operation location="/GetOrderStatistics" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
    <wsdl:operation name="IssueShippingFeeCredit">
      <http:operation location="/IssueShippingFeeCredit" />
      <wsdl:input>
        <mime:content type="application/x-www-form-urlencoded" />
      </wsdl:input>
      <wsdl:output>
        <mime:content part="Body" type="text/xml" />
      </wsdl:output>
    </wsdl:operation>
  </wsdl:binding>
  <wsdl:service name="OrderService">
    <wsdl:port name="OrderServiceSoap" binding="tns:OrderServiceSoap">
      <soap:address location="http://api-maxiva.aptos.io/orderservice.asmx" />
    </wsdl:port>
    <wsdl:port name="OrderServiceSoap12" binding="tns:OrderServiceSoap12">
      <soap12:address location="http://api-maxiva.aptos.io/orderservice.asmx" />
    </wsdl:port>
    <wsdl:port name="OrderServiceHttpGet" binding="tns:OrderServiceHttpGet">
      <http:address location="http://api-maxiva.aptos.io/orderservice.asmx" />
    </wsdl:port>
    <wsdl:port name="OrderServiceHttpPost" binding="tns:OrderServiceHttpPost">
      <http:address location="http://api-maxiva.aptos.io/orderservice.asmx" />
    </wsdl:port>
  </wsdl:service>
</wsdl:definitions>