namespace OefLes1;

class Program
{
    static List<Member> members = new List<Member>()
    {
        new Member("Emma", 17, "Tennis", 12, true),
        new Member("Lucas", 21, "Voetbal", 8, false),
        new Member("Noah", 16, "Zwemmen", 15, true),
        new Member("Mila", 24, "Tennis", 5, false),
        new Member("Finn", 19, "Voetbal", 20, true),
        new Member("Louise", 22, "Zwemmen", 9, true),
        new Member("Liam", 15, "Tennis", 3, false),
        new Member("Julie", 18, "Voetbal", 14, true)
    };

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("========== SPORTCLUBBEHEER ==========");
            Console.WriteLine("1. Alle leden weergeven");
            Console.WriteLine("2. Nieuw lid toevoegen");
            Console.WriteLine("3. Lid verwijderen");
            Console.WriteLine("4. Leden zoeken op sport");
            Console.WriteLine("5. Lidgegevens aanpassen");
            Console.WriteLine("6. Leden sorteren op aantal trainingen");
            Console.WriteLine("7. Statistieken weergeven");
            Console.WriteLine("8. Leden met onbetaald lidgeld weergeven");
            Console.WriteLine("9. Trainingen registreren");
            Console.WriteLine("10. Lijst met actieve leden maken");
            Console.WriteLine("0. Programma afsluiten");
            Console.Write("\nMaak je keuze: ");

            int.TryParse(Console.ReadLine(), out choice);

            switch (choice)
            {
                case 1:
                    ShowMembers();
                    break;
                case 2:
                    AddMember();
                    break;
                case 3:
                    RemoveMember();
                    break;
                case 4:
                    SearchSport();
                    break;
                case 5:
                    UpdateMember();
                    break;
                case 6:
                    SortMembers();
                    break;
                case 7:
                    ShowStatistics();
                    break;
                case 8:
                    ShowUnpaidMembers();
                    break;
                case 9:
                    RegisterTrainings();
                    break;
                case 10:
                    ShowActiveMembers();
                    break;
                case 0:
                    Console.WriteLine("Programma afgesloten.");
                    break;
                default:
                    Console.WriteLine("Ongeldige keuze.");
                    break;
            }

        } while (choice != 0);
    }

    static void ShowMembers()
    {
        if (members.Count == 0)
        {
            Console.WriteLine("Er zijn geen leden.");
            return;
        }

        foreach (Member member in members)
        {
            Console.WriteLine(member);
        }
    }

    static void AddMember()
    {
        Console.Write("Naam: ");
        string name = Console.ReadLine();

        int age;
        do
        {
            Console.Write("Leeftijd: ");
        } while (!int.TryParse(Console.ReadLine(), out age) || age < 6);

        string sport;
        do
        {
            Console.Write("Sport (Tennis, Voetbal, Zwemmen): ");
            sport = Console.ReadLine();
        } while (!IsValidSport(sport));

        int trainings;
        do
        {
            Console.Write("Aantal trainingen: ");
        } while (!int.TryParse(Console.ReadLine(), out trainings) || trainings < 0);

        bool paid = ReadPaidStatus();

        members.Add(new Member(name, age, sport, trainings, paid));

        Console.WriteLine("Lid toegevoegd.");
    }

    static void RemoveMember()
    {
        Console.Write("Naam van het lid: ");
        string name = Console.ReadLine();

        Member member = members.FirstOrDefault(m =>
            m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (member != null)
        {
            members.Remove(member);
            Console.WriteLine("Lid verwijderd.");
        }
        else
        {
            Console.WriteLine("Lid niet gevonden.");
        }
    }

    static void SearchSport()
    {
        Console.Write("Welke sport zoek je? ");
        string sport = Console.ReadLine();

        List<Member> result = members.Where(m =>
            m.Sport.Equals(sport, StringComparison.OrdinalIgnoreCase)).ToList();

        if (result.Count == 0)
        {
            Console.WriteLine("Geen leden gevonden voor deze sport.");
        }
        else
        {
            foreach (Member member in result)
            {
                Console.WriteLine(member);
            }
        }
    }

    static void UpdateMember()
    {
        Console.Write("Naam van het lid: ");
        string name = Console.ReadLine();

        Member member = members.FirstOrDefault(m =>
            m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (member == null)
        {
            Console.WriteLine("Lid niet gevonden.");
            return;
        }

        Console.WriteLine("1. Naam");
        Console.WriteLine("2. Leeftijd");
        Console.WriteLine("3. Sport");
        Console.WriteLine("4. Aantal trainingen");
        Console.WriteLine("5. Lidgeld betaald");
        Console.Write("Wat wil je aanpassen? ");

        int choice;
        int.TryParse(Console.ReadLine(), out choice);

        switch (choice)
        {
            case 1:
                Console.Write("Nieuwe naam: ");
                member.Name = Console.ReadLine();
                break;

            case 2:
                int age;
                do
                {
                    Console.Write("Nieuwe leeftijd: ");
                } while (!int.TryParse(Console.ReadLine(), out age) || age < 6);

                member.Age = age;
                break;

            case 3:
                string sport;
                do
                {
                    Console.Write("Nieuwe sport: ");
                    sport = Console.ReadLine();
                } while (!IsValidSport(sport));

                member.Sport = sport;
                break;

            case 4:
                int trainings;
                do
                {
                    Console.Write("Nieuw aantal trainingen: ");
                } while (!int.TryParse(Console.ReadLine(), out trainings) || trainings < 0);

                member.Trainings = trainings;
                break;

            case 5:
                member.MembershipPaid = ReadPaidStatus();
                break;

            default:
                Console.WriteLine("Ongeldige keuze.");
                return;
        }

        Console.WriteLine("Gegevens aangepast.");
    }

    static void SortMembers()
    {
        members = members.OrderBy(m => m.Trainings).ToList();

        Console.WriteLine("Leden gesorteerd:");
        ShowMembers();
    }

    static void ShowStatistics()
    {
        if (members.Count == 0)
        {
            Console.WriteLine("Er zijn geen leden.");
            return;
        }

        Console.WriteLine("Totaal aantal leden: " + members.Count);
        Console.WriteLine("Gemiddelde leeftijd: " + members.Average(m => m.Age));
        Console.WriteLine("Totaal aantal trainingen: " + members.Sum(m => m.Trainings));

        Member leastTrainings = members.OrderBy(m => m.Trainings).First();
        Console.WriteLine("Minste trainingen: " + leastTrainings.Name +
                          " (" + leastTrainings.Trainings + ")");

        Console.WriteLine("Lidgeld betaald: " + members.Count(m => m.MembershipPaid));
        Console.WriteLine("Lidgeld niet betaald: " + members.Count(m => !m.MembershipPaid));
    }

    static void ShowUnpaidMembers()
    {
        List<Member> unpaid = members.Where(m => !m.MembershipPaid).ToList();

        foreach (Member member in unpaid)
        {
            Console.WriteLine(member);
        }

        Console.WriteLine("Aantal leden met onbetaald lidgeld: " + unpaid.Count);
    }

    static void RegisterTrainings()
    {
        Console.Write("Naam van het lid: ");
        string name = Console.ReadLine();

        Member member = members.FirstOrDefault(m =>
            m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (member == null)
        {
            Console.WriteLine("Lid niet gevonden.");
            return;
        }

        int trainings;
        do
        {
            Console.Write("Hoeveel trainingen heeft het lid gevolgd? ");
        } while (!int.TryParse(Console.ReadLine(), out trainings) || trainings <= 0);

        member.Trainings += trainings;

        Console.WriteLine("Nieuw totaal aantal trainingen: " + member.Trainings);
    }

    static void ShowActiveMembers()
    {
        List<Member> activeMembers = members.Where(m => m.Trainings >= 10).ToList();

        foreach (Member member in activeMembers)
        {
            Console.WriteLine(member);
        }

        double percentage = 0;

        if (members.Count > 0)
        {
            percentage = (double)activeMembers.Count / members.Count * 100;
        }

        Console.WriteLine("Aantal actieve leden: " + activeMembers.Count);
        Console.WriteLine("Percentage actieve leden: " + percentage.ToString("F2") + "%");
    }

    static bool IsValidSport(string sport)
    {
        return sport.Equals("Tennis", StringComparison.OrdinalIgnoreCase) ||
               sport.Equals("Voetbal", StringComparison.OrdinalIgnoreCase) ||
               sport.Equals("Zwemmen", StringComparison.OrdinalIgnoreCase);
    }

    static bool ReadPaidStatus()
    {
        string answer;

        do
        {
            Console.Write("Lidgeld betaald? (Ja/Nee): ");
            answer = Console.ReadLine();
        } while (!answer.Equals("Ja", StringComparison.OrdinalIgnoreCase) &&
                 !answer.Equals("Nee", StringComparison.OrdinalIgnoreCase));

        return answer.Equals("Ja", StringComparison.OrdinalIgnoreCase);
    }
}