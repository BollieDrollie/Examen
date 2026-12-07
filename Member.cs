namespace OefLes1;

public class Member
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Sport { get; set; }
    public int Trainings { get; set; }
    public bool MembershipPaid { get; set; }

    public Member(string name, int age, string sport, int trainings, bool membershipPaid)
    {
        Name = name;
        Age = age;
        Sport = sport;
        Trainings = trainings;
        MembershipPaid = membershipPaid;
    }

    public override string ToString()
    {
        return Name + " | Leeftijd: " + Age +
               " | Sport: " + Sport +
               " | Trainingen: " + Trainings +
               " | Lidgeld betaald: " + (MembershipPaid ? "Ja" : "Nee");
    }
}