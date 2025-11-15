namespace MPD;

[Cmdlet(VerbsCommon.New, "Partition")]
public class NewPartition: MpdCmdlet {
	[Parameter(
		Mandatory = true,
		Position = 0,
		HelpMessage = "The partition name to create"
	)]
	public string Name { get; set; }

	protected override void ProcessRecord() {
		using var mpc = this.Connect();
		var existing = mpc.ListPartitions();
		if (existing.Contains(this.Name)) {
			throw new ArgumentException($"Partition '{this.Name}' already exists.", "Name");
		}
		mpc.NewPartition(this.Name);
	}
}
