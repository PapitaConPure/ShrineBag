namespace ShrineBag.Settings {
	internal static partial class ModSettings {
		private static string Paragraph(params string[] lines)
			=> string.Join("\n", lines);

		private static string Note(string note)
			=> $"\n<style=cSub>< ! > {note}</style>";
	}
}
