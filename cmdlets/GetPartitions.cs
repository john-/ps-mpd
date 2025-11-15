namespace MPD;

[Cmdlet(VerbsCommon.Get, "Partitions")]
[OutputType(typeof(string))]
public class GetPartitions: MpdCmdlet {
	protected override void ProcessRecord() {
		using var mpc = this.Connect();
		var partitions = mpc.ListPartitions();
		foreach (var partition in partitions) {
			WriteObject(partition);
		}
	}
}
