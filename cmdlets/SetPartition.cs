namespace MPD;

[Cmdlet(VerbsCommon.Set, "Partition")]
public class SetPartition: MpdCmdlet {
	[Parameter(
		Mandatory = true,
		Position = 0,
		HelpMessage = "The partition name to set"
	)]
	public string Name { get; set; }

	protected override void ProcessRecord() {
		if (this.Name == "default") {
			Mpd.Options = new MpdOptions { 
				Endpoint = Mpd.Options.Endpoint,
				Password = Mpd.Options.Password,
				Partition = null
			};
		} else {
			// Validate that the partition exists
			using var mpc = this.Connect();
			var availablePartitions = mpc.ListPartitions();
			if (!availablePartitions.Contains(this.Name)) {
				throw new ArgumentException($"Partition '{this.Name}' does not exist. Available partitions: {string.Join(", ", availablePartitions)}", "Name");
			}
			Mpd.Options = new MpdOptions { 
				Endpoint = Mpd.Options.Endpoint,
				Password = Mpd.Options.Password,
				Partition = this.Name
			};
		}
	}
}

