// interface ISwitchable
// {
//     void TurnOn();
//     void TurnOff();
// }

// class Television : ISwitchable
// {
//     public void TurnOn()
//     {
//         Console.WriteLine("Fernseher eingeschaltet");
//     }

//     public void TurnOff()
//     {
//         Console.WriteLine("Fernseher ausgeschaltet");
//     }
// }

// class Computer : ISwitchable
// {
//     public void TurnOff()
//     {
//         Console.WriteLine("Computer eingeschaltet");
//     }

//     public void TurnOn()
//     {
//         Console.WriteLine("Computer ausgeschaltet");
//     }

//     public void UnrealTournamentSPieln() {}
// }

// interface IPrintable
// {
//     void Print();
// }

// interface ISaveable
// {
//     void Save();
// }

// class Document : ISaveable, IPrintable
// {
//     public void Print()
//     {
//         Console.WriteLine("Dokument wird gedruckt");
//     }

//     public void Save()
//     {
//         Console.WriteLine("Dokument wird gespeichert");
//     }
// }

// class Animal
// {
    
// }

// interface IWalkable
// {
//     void Walk();
// }

// interface ISwimmable
// {
//     void Swim();
// }

// class Dog : Animal, IWalkable, ISwimmable
// {
//     public void Swim()
//     {
//         throw new NotImplementedException();
//     }

//     public void Walk()
//     {
//         throw new NotImplementedException();
//     }
// }