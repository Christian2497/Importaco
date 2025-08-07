using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Entities
{
    public class LineDescriptions
    {
		public int Id { get; set; }
		public string Name { get; set; }
		public string LineLetterIdentifier { get; set; }
		public int PaletizerId { get; set; }
		public int VerifierId { get; set; }
		public int LineOrigin { get; set; }
		public int ProductId { get; set; }
		public bool IsFaultModeOn { get; set; }
		public bool IsGPIOModeOn { get; set; }
		public bool IsVerifierModeOn { get; set; }
		public int TimeToVerifier { get; set; }
	}
}
