namespace MPD;

[Cmdlet(VerbsCommon.Remove, "Partition")]
public class DeletePartition: MpdCmdlet {
	[Parameter(
		Mandatory = true,
		Position = 0,
		HelpMessage = "The partition name to delete"
	)]
	public string Name { get; set; }

	protected override void ProcessRecord() {
		using var mpc = this.Connect();
		var existing = mpc.ListPartitions();
		if (!existing.Contains(this.Name)) {
			throw new ArgumentException($"Partition '{this.Name}' does not exist.", "Name");
		}
		mpc.DeletePartition(this.Name);
	}
}
