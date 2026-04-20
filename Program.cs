using System.Text.Json;

// deserialize mario json from file into List<Mario>
List<Character> dks = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("dk.json"))!;
// deserialize mario json from file into List<Mario>
List<Character> marios = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("mario.json"))!;
// combine all characters into 1 list
List<Character> characters = [];
characters.AddRange(dks);
characters.AddRange(marios);

// display all characters
// foreach(Character character in characters)
// {
//   Console.WriteLine(character.Display());
// }
Console.Clear();

// display first character
// Console.WriteLine(characters.First().Display());

// display the first 5 characters
// foreach(Character character in characters.Take(5))
// {
//   Console.WriteLine(character.Display());
// }

// display every character except the first 5
// foreach(Character character in characters.Skip(5))
// {
//   Console.WriteLine(character.Display());
// }

// display characters 6-10
// foreach(Character character in characters.Skip(5).Take(5))
// {
//   Console.WriteLine(character.Display());
// }

// display last character
// Console.WriteLine(characters.Last().Display());

// first year character created
// Console.WriteLine(characters.Min(c => c.YearCreated));

// oldest character
// Console.WriteLine(characters.First(c => c.YearCreated == characters.Min(c => c.YearCreated)).Display());

// are there any characters created in 1995?
// bool Character1995 = characters.Any(c => c.YearCreated == 1995);
// Console.WriteLine($"Are there characters created in 1995: {Character1995}");
// how many characters were created in 1995
// Console.WriteLine($"How many? {characters.Count(c => c.YearCreated == 1995)}");
// which characters were created in 1995
// foreach(CharacterDTO characterDTO in characters.Where(c => c.YearCreated == 1995).Select(c => new CharacterDTO{ Id = c.Id, Name = c.Name, Series = c.Series }).OrderBy(c => c.Name))
// {
//   Console.WriteLine(characterDTO.Display());
// }

// how many characters in total (all series)?
// int CharacterCount = characters.Count();
// Console.WriteLine($"There are {CharacterCount} characters in all series");
// how many characters appear in the Mario series?
// int MarioCount = characters.Where(c => c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {MarioCount} characters in the Mario series");
// how many characters appear in the Donkey Kong series?
// int DkCount = characters.Where(c => c.Series.Contains("Donkey Kong")).Count();
// Console.WriteLine($"There are {DkCount} characters in the Donkey Kong series");
// how many characters appear in the Mario & Donkey Kong series?
// int DkMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {DkMarioCount} characters that appear in Mario and Donkey Kong series");
// which characters (name only) appear in Mario and Donkey Kong?
// foreach(String? name in characters.Where(c => c.Series.Contains("Donkey Kong") && c.Series.Contains("Mario")).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// how many characters appear in Donkey Kong and not in Mario?
// int DkNotMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && !c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {DkNotMarioCount} characters that appear in Donkey Kong and Not in Mario series");

// which character(s) has/have the most alias's?
// foreach(var obj in characters.Where(c => c.Alias.Count() == characters.Max(c => c.Alias.Count())).Select(c => new {c.Name, c.Alias})){
//   Console.WriteLine($"{obj.Name} has {obj.Alias.Count()} alias(s):\n\t{String.Join(", ", obj.Alias)}");
// }

// how many letters make up the longest character name(s)
// int LengthOfName = characters.Max(c => c.Name!.Length);
// Console.WriteLine($"There are {characters.Max(c => c.Name!.Length)} letters in the longest character's name");
// which characters have the longest name?
// foreach(string? name in characters.Where(c => c.Name!.Length == LengthOfName).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }

// all characters grouped by year created
// var CharactersByYearCreated = characters.GroupBy(c => c.YearCreated);
// foreach(var characterByYearCreated in CharactersByYearCreated)
// {
//   Console.WriteLine(characterByYearCreated.Key);
//   foreach(var character in characterByYearCreated) {
//     Console.WriteLine($"\t{character.Name}");
//   }
// }

// Number of characters created in 1981 (all series)
// var CharactersCreatedIn1981 = characters.Where(c => c.YearCreated == 1981);
// Console.WriteLine($"There are {CharactersCreatedIn1981.Count()} characters created in 1981");

// List the character(s) created in that 1981 (all series) - return character name and series only.
//  foreach(var character in CharactersCreatedIn1981.Select(c => new {c.Name, c.Series}))
//  {
//    Console.WriteLine($"{character.Name} appears in the {String.Join(", ", character.Series)} series");
//  }

// How many character(s) were created in 1981 (Mario series)?
//  var MarioCharactersCreatedIn1981 = characters.Where(c => c.YearCreated == 1981 && c.Series.Contains("Mario"));
//  Console.WriteLine($"There are {MarioCharactersCreatedIn1981.Count()} characters created in 1981 in the Mario series");

// List the character(s) created in that 1981 (Mario series) - return character name only.
//  foreach(var character in MarioCharactersCreatedIn1981.Select(c => c.Name))
//  {
//    Console.WriteLine($"{character} was created in 1981 in the Mario series");
//  }

// How many character(s) were created in 1981 (Donkey Kong series)?
  // var DkCharactersCreatedIn1981 = characters.Where(c => c.YearCreated == 1981 && c.Series.Contains("Donkey Kong"));
  // Console.WriteLine($"There are {DkCharactersCreatedIn1981.Count()} characters created in 1981 in the Donkey Kong series");

// List the character(s) created in that 1981 (Donkey Kong series) - return character name only.
  // foreach(var character in DkCharactersCreatedIn1981.Select(c => c.Name))
  // {
  //   Console.WriteLine($"{character} was created in 1981 in the Donkey Kong series");
  // }

  // How many character(s) made their first appearance in Donkey Kong 64?
  //  var Dk64Characters = characters.Where(c => c.FirstAppearance == "Donkey Kong 64");
  //  Console.WriteLine($"There are {Dk64Characters.Count()} characters that made their first appearance in Donkey Kong 64");

  // List the character(s) that made their first appearance in Donkey Kong 64 - return character name only.
  //  foreach(var character in Dk64Characters.Select(c => c.Name))
  //  {
  //    Console.WriteLine($"{character} made their first appearance in Donkey Kong 64");
  //  }

  // Are there any character(s) with no alias (all series)?
    // var CharactersWithNoAlias = characters.Where(c => c.Alias.Count() == 0);
    // if(CharactersWithNoAlias.Count() > 0) {
    //   Console.WriteLine("There are characters with no alias");
    // }
    // else {
    //   Console.WriteLine("There are no characters with no alias");
    // }

  // How many character(s) with no alias (all series)?
    // Console.WriteLine($"There are {CharactersWithNoAlias.Count()} characters with no alias");

  // List the character(s) with no alias (all series) - return character name, alias and series only.
    // foreach(var character in CharactersWithNoAlias.Select(c => new {c.Name, c.Alias, c.Series}))
    // {
    //   Console.WriteLine($"{character.Name} appears in the {String.Join(", ", character.Series)} series with no aliases {String.Join(", ", character.Alias)}");
    // }

  //  Are there any character(s) with no alias (Mario series)?
    //  var MarioCharactersWithNoAlias = characters.Where(c => c.Alias.Count() == 0 && c.Series.Contains("Mario"));
    //  if(MarioCharactersWithNoAlias.Count() > 0) {
    //    Console.WriteLine("There are characters with no alias in the Mario series");
    //  }
    //  else {
    //    Console.WriteLine("There are no characters with no alias in the Mario series");
    //  }
  // How many character(s) with no alias (Mario series)?
      // Console.WriteLine($"There are {MarioCharactersWithNoAlias.Count()} characters with no alias in the Mario series");

  // List the character(s) with no alias (Mario series) - return character name and alias only.
      // foreach(var character in MarioCharactersWithNoAlias.Select(c => new {c.Name, c.Alias}))
      // {
      //   Console.WriteLine($"{character.Name} appears in the Mario series with no aliases {String.Join(", ", character.Alias)}");
      // }
// Are there any character(s) with no alias (Donkey Kong series)?
  // var DkCharactersWithNoAlias = characters.Where(c => c.Alias.Count() == 0 && c.Series.Contains("Donkey Kong"));
  // if(DkCharactersWithNoAlias.Count() > 0) {
  //   Console.WriteLine("There are characters with no alias in the Donkey Kong series");
  // }
  // else {
  //   Console.WriteLine("There are no characters with no alias in the Donkey Kong series");
  // }
// How many character(s) with no alias (Donkey Kong series)?
    // Console.WriteLine($"There are {DkCharactersWithNoAlias.Count()} characters with no alias in the Donkey Kong series");

// List the character(s) with no alias (Donkey Kong series) - return character name and alias only.
    // foreach(var character in DkCharactersWithNoAlias.Select(c => new {c.Name, c.Alias}))
    // {
    //   Console.WriteLine($"{character.Name} appears in the Donkey Kong series with no aliases {String.Join(", ", character.Alias)}");
    // }

// Do any character(s) have an alias of Snowmad King (return type must be boolean)?
// bool SnowmadKingAlias = characters.Any(c => c.Alias.Contains("Snowmad King"));
// Console.WriteLine($"Is there a character with the alias Snowmad King: {SnowmadKingAlias}");

// List the character(s) that have an alias of Snowmad King - return character name and alias only.
// var SnowmadKingCharacters = characters.Where(c => c.Alias.Contains("Snowmad King"));
// foreach(var character in SnowmadKingCharacters.Select(c => new {c.Name, c.Alias}))
// {
//   Console.WriteLine($"{character.Name} has the alias Snowmad King");
// }

// Do any character(s) that have an alias of Winter Kong (return type must be boolean)?
// bool WinterKongAlias = characters.Any(c => c.Alias.Contains("Winter Kong"));
// Console.WriteLine($"Is there a character with the alias Winter Kong: {WinterKongAlias}");

// List the character(s) that have an alias of Winter Kong - return character name and alias only.
// var WinterKongCharacters = characters.Where(c => c.Alias.Contains("Winter Kong"));
// foreach(var character in WinterKongCharacters.Select(c => new {c.Name, c.Alias}))
// {
//   Console.WriteLine($"{character.Name} has the alias Winter Kong");
// }

// How many character(s) have a species of Kremling?
// int KremlingSpeciesCount = characters.Where(c => c.Species.Contains("Kremling")).Count();
// Console.WriteLine($"There are {KremlingSpeciesCount} characters with the species of Kremling");

// List the character(s) that have a species of Kremling - return character name only.
// var KremlingCharacters = characters.Where(c => c.Species.Contains("Kremling"));
// foreach(var character in KremlingCharacters.Select(c => new {c.Name}))
// {
//   Console.WriteLine($"{character.Name} has the species of Kremling");
// }

// How many character(s) in the Mario series are Human species?
// int MarioHumanSpeciesCount = characters.Where(c => c.Series.Contains("Mario") && c.Species.Contains("Human")).Count();
// Console.WriteLine($"There are {MarioHumanSpeciesCount} characters in the Mario series with the species of Human");

// List the character(s) in the Mario series that are Human species - return character name only.
// var MarioHumanCharacters = characters.Where(c => c.Series.Contains("Mario") && c.Species.Contains("Human"));
// foreach(var character in MarioHumanCharacters.Select(c => new {c.Name}))
// {
//   Console.WriteLine($"{character.Name} has the species of Human");
// }

// How many character(s) in the Mario series are Koopa species?
// int MarioKoopaSpeciesCount = characters.Where(c => c.Series.Contains("Mario") && c.Species.Contains("Koopa")).Count();
// Console.WriteLine($"There are {MarioKoopaSpeciesCount} characters in the Mario series with the species of Koopa");

// List the character(s) in the Mario series that are Koopa species - return character name only.
// var MarioKoopaCharacters = characters.Where(c => c.Series.Contains("Mario") && c.Species.Contains("Koopa"));
// foreach(var character in MarioKoopaCharacters.Select(c => new {c.Name}))
// {
//   Console.WriteLine($"{character.Name} has the species of Koopa");
// }

// How many character(s) in the Mario series are something other than Human or Koopa species?
// int MarioOtherSpeciesCount = characters.Where(c => c.Series.Contains("Mario") && !c.Species.Contains("Human") && !c.Species.Contains("Koopa")).Count();
// Console.WriteLine($"There are {MarioOtherSpeciesCount} characters in the Mario series with a species other than Human or Koopa");

// List the character(s) in the Mario series that are something other than Human or Koopa species - return character name and species only.
// var MarioOtherSpeciesCharacters = characters.Where(c => c.Series.Contains("Mario") && !c.Species.Contains("Human") && !c.Species.Contains("Koopa"));
// foreach(var character in MarioOtherSpeciesCharacters.Select(c => new {c.Name, c.Species}))
// {
//   Console.WriteLine($"{character.Name} has the species of {character.Species}");
// }

// List the character(s) in the Donkey Kong series that are something other than Human or Kong species - return character name and species only.
var DkOtherSpeciesCharacters = characters.Where(c => c.Series.Contains("Donkey Kong") && !c.Species.Contains("Human") && !c.Species.Contains("Kong"));
foreach(var character in DkOtherSpeciesCharacters.Select(c => new {c.Name, c.Species}))
{
  Console.WriteLine($"{character.Name} has the species of {character.Species}");
}
