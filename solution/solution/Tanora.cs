using System;

public class Tanora
{
	public string oraKezdete { get; set; }
	public string hetNapja { get; set; }
	public int oraSzama { get; set; }
	public int oraSorszama { get; set; }
	public string eredetiPedagogus { get; set; }
	public string helyettesitoPedagogus { get; set; }
    public string helyettesitesTipusa { get; set; }
    public string osztaly { get; set; }
	public string tantargy { get; set; }
	public string terem { get; set; }
	public bool elmaradtMegtartott { get; set; }

    public Tanora(
            string oraKezdete,
            string hetNapja,
            int oraSzama,
            int oraSorszama,
            string eredetiPedagogus,
            string helyettesitoPedagogus,
            string helyettesitesTipusa,
            string osztaly,
            string tantargy,
            string terem,
            bool elmaradtMegtartott)
    {
        this.oraKezdete = oraKezdete;
        this.hetNapja = hetNapja;
        this.oraSzama = oraSzama;
        this.oraSorszama = oraSorszama;
        this.eredetiPedagogus = eredetiPedagogus;
        this.helyettesitoPedagogus = helyettesitoPedagogus;
        this.helyettesitesTipusa = helyettesitesTipusa;
        this.osztaly = osztaly;
        this.tantargy = tantargy;
        this.terem = terem;
        this.elmaradtMegtartott = elmaradtMegtartott;
    }
}
