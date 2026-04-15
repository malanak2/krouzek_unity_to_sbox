using Sandbox;

[CustomEditor]
public class SpawnEditor : ControlWidget
{
	private int selectedPoint = -1;
	private int selectedWaveIndex = 0;
	
	public SpawnEditor( SerializedProperty property ) : base( property )
	{
		Layout = Layout.Column();
		Layout.Spacing = 4;

		var spawner = property.GetValue<Spawner>();
		if ( spawner == null ) return;

		// 1. Wave Selection (Equivalent to RadioButtonGroup)
		var waveDropdown = new ComboBox();
		UpdateWaveDropdown( waveDropdown, spawner );
        
		waveDropdown.MouseClick += ( ) =>
		{
			selectedWaveIndex = waveDropdown.CurrentIndex;
			// Force the inspector to redraw/update if needed
			Update(); 
		};
		Layout.Add( waveDropdown );

		// 2. Draw default properties (this automatically handles the lists)
		var sheet = new ControlSheet();
		sheet.AddObject( spawner.waves[selectedWaveIndex].GetSerialized() );
		Layout.Add( sheet );
	}

	private void UpdateWaveDropdown( ComboBox dropdown, Spawner spawner )
	{
		dropdown.Clear();
		if ( spawner.waves == null ) return;

		for ( int i = 0; i < spawner.waves.Count; i++ )
		{
			var wave = spawner.waves[i];
			string name = wave != null ? wave.ResourceName : $"Wave {i}";
			dropdown.AddItem( name, "waves" ); // "waves" is the icon
		}
		dropdown.CurrentIndex = selectedWaveIndex;
	}	
}
