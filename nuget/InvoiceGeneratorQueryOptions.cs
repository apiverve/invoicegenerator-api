using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.InvoiceGenerator
{
    /// <summary>
    /// Query options for the Invoice Generator API
    /// </summary>
    public class InvoiceGeneratorQueryOptions
    {
        /// <summary>
        /// The invoice number
        /// </summary>
        [JsonProperty("invoiceNumber")]
        public string InvoiceNumber { get; set; }

        /// <summary>
        /// The invoice date (YYYY-MM-DD format)
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// The name of the person or company issuing the invoice
        /// </summary>
        [JsonProperty("from_name")]
        public string From_name { get; set; }

        /// <summary>
        /// The street address of the person or company issuing the invoice
        /// </summary>
        [JsonProperty("from_street")]
        public string From_street { get; set; }

        /// <summary>
        /// The city of the person or company issuing the invoice
        /// </summary>
        [JsonProperty("from_city")]
        public string From_city { get; set; }

        /// <summary>
        /// The state, province or region of the person or company issuing the invoice (optional; left out of the address when blank)
        /// </summary>
        [JsonProperty("from_state")]
        public string From_state { get; set; }

        /// <summary>
        /// The postal or ZIP code of the person or company issuing the invoice (optional; any country's format)
        /// </summary>
        [JsonProperty("from_zip")]
        public string From_zip { get; set; }

        /// <summary>
        /// The country of the person or company issuing the invoice, printed as its own address line (optional)
        /// </summary>
        [JsonProperty("from_country")]
        public string From_country { get; set; }

        /// <summary>
        /// VAT, GST, ABN or other tax registration number of the person or company issuing the invoice, printed as a Tax ID line (optional)
        /// </summary>
        [JsonProperty("from_taxId")]
        public string From_taxId { get; set; }

        /// <summary>
        /// The name of the person or company being invoiced
        /// </summary>
        [JsonProperty("to_name")]
        public string To_name { get; set; }

        /// <summary>
        /// The street address of the person or company being invoiced
        /// </summary>
        [JsonProperty("to_street")]
        public string To_street { get; set; }

        /// <summary>
        /// The city of the person or company being invoiced
        /// </summary>
        [JsonProperty("to_city")]
        public string To_city { get; set; }

        /// <summary>
        /// The state, province or region of the person or company being invoiced (optional; left out of the address when blank)
        /// </summary>
        [JsonProperty("to_state")]
        public string To_state { get; set; }

        /// <summary>
        /// The postal or ZIP code of the person or company being invoiced (optional; any country's format)
        /// </summary>
        [JsonProperty("to_zip")]
        public string To_zip { get; set; }

        /// <summary>
        /// The country of the person or company being invoiced, printed as its own address line (optional)
        /// </summary>
        [JsonProperty("to_country")]
        public string To_country { get; set; }

        /// <summary>
        /// VAT, GST, ABN or other tax registration number of the person or company being invoiced, printed as a Tax ID line (optional)
        /// </summary>
        [JsonProperty("to_taxId")]
        public string To_taxId { get; set; }

        /// <summary>
        /// The job or project associated with the invoice
        /// </summary>
        [JsonProperty("job")]
        public string Job { get; set; }

        /// <summary>
        /// The payment terms for the invoice
        /// </summary>
        [JsonProperty("paymentTerms")]
        public string PaymentTerms { get; set; }

        /// <summary>
        /// The due date for the invoice (YYYY-MM-DD format). When omitted it is the invoice date plus N days for Net N payment terms, otherwise the invoice date
        /// </summary>
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        /// <summary>
        /// The discount to be applied to the invoice
        /// </summary>
        [JsonProperty("discount")]
        public double? Discount { get; set; }

        /// <summary>
        /// The sales tax rate for the invoice as a percentage, applied to the subtotal after discount (e.g. 7.5 for 7.5%)
        /// </summary>
        [JsonProperty("salesTax")]
        public double? SalesTax { get; set; }

        /// <summary>
        /// Label for the tax row, for example VAT or GST (default: Sales Tax)
        /// </summary>
        [JsonProperty("taxLabel")]
        public string TaxLabel { get; set; }

        /// <summary>
        /// Public http(s) URL of an image to use as the invoice logo (max 2 MB, fetched with a 5 second timeout). The invoice has no logo when this is omitted or the image can't be loaded
        /// </summary>
        [JsonProperty("logoURL")]
        public string LogoURL { get; set; }

        /// <summary>
        /// The currency code for the invoice; amounts are labelled with it and use its decimal places
        /// </summary>
        [JsonProperty("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// The items being invoiced, one object per line: qty, description, unit_price (quantity and price are accepted as aliases)
        /// </summary>
        [JsonProperty("items")]
        public object Items { get; set; }
    }
}
