namespace AntFarmer.Sim;

/// <summary>The colony-wide focus a commander sets. Each ant weighs its own choices by it.</summary>
public enum Stance
{
    Explore,  // scout unexplored areas
    Expand,   // gather; fighters guard
    Defend,   // everyone who can fight stays near the nest
    Amass,    // build up a strike group at home; don't attack yet
    Raid,     // flyers and spare soldiers go after enemy workers
    Assault,  // the strike group goes for the enemy nest
}
