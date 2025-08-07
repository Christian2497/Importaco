using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Entities
{
    public class PrintedProducts
    {
		public int Id { get; set; }
		public int LineDescriptionId { get; set; }
		public int PalletizerId { get; set; }
		public string SSCC { get; set; }
		public string Lot { get; set; }
		public DateTime BestBefore { get; set; }
		public DateTime PrintedOn { get; set; }
		public string SAPStatus { get; set; }
		public string IdProduct { get; set; }
		public string Description1 { get; set; }
		public string Description2 { get; set; }
		public string Description3 { get; set; }
		public string Description4 { get; set; }
		public string EAN { get; set; }
		public string DUN14 { get; set; }
		public int GroupUnits { get; set; }
		public int PalletBoxes { get; set; }
		public string UnitaryLabelFormat { get; set; }
		public string GroupLabelFormat { get; set; }
		public string PalletLabelFormat { get; set; }
		public int BestBeforeUnits { get; set; }
		public int BestBeforeQty { get; set; }
		public string CustomField1 { get; set; }
		public string CustomField2 { get; set; }
		public string CustomField3 { get; set; }
		public string CustomField4 { get; set; }
		public string CustomField5 { get; set; }
		public string CustomField6 { get; set; }
		public string CustomField7 { get; set; }
		public string CustomField8 { get; set; }
		public string CustomField9 { get; set; }
		public string CustomField10 { get; set; }
		public string CustomField11 { get; set; }
		public string CustomField12 { get; set; }
		public string CustomField13 { get; set; }
		public string CustomField14 { get; set; }
		public string CustomField15 { get; set; }
		public string CustomField16 { get; set; }
		public string CustomField17 { get; set; }
		public string CustomField18 { get; set; }
		public string CustomField19 { get; set; }
		public string CustomField20 { get; set; }
		public string Origen { get; set; }
	}
}
