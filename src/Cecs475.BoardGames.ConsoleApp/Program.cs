using Cecs475.BoardGames.ConsoleView;
using Cecs475.BoardGames.Model;
using System.Reflection;
using System.Text.Json;

namespace Cecs475.BoardGames.ConsoleApp {

	class Program {
		public static void Main(string[] args) {
			// Do not remove the next line, otherwise you won't be able to load strong-named assemblies.
			AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;

			List<IConsoleFactory> factories = [];
			// TODO: you must enumerate the files in the "games" directory, looking for any that end with ".json".
			// Deserialize such a file into a "GameType" object, which you will have to define yourself,
			// having public properties that match the fields of the JSON objects. 
			// Loop through each of the libraries in the GameType object, and use "Assembly.Load" to load them
			// into an Assembly object. Try to use that Assembly object to get the Type corresponding to the json
			// object's "factoryClass" field using .GetType(). If that results in null, continue on;
			// otherwise, use Activator.CreateInstance to construct an instance of the factory class
			// and add it to the "factories" list above.







			// These lines will display a menu of detected games, assuming you loaded them correctly
			// during the previous TODO item.
			if (factories.Count == 0) {
				Console.WriteLine("Could not find any games to play!");
				Environment.Exit(0);
			}
			Console.WriteLine("Choose a game:");
			for (int i = 0; i < factories.Count; ++i) {
				IConsoleFactory option = factories[i];
				Console.WriteLine($"{i + 1}: {option.Name}");
			}

			// Read a game choice, then find the corresponding factory, and use it to construct 
			// a board and a view.
			int gameChoice = int.Parse(Console.ReadLine() ?? "1");
			if (gameChoice < 1 || gameChoice > factories.Count) {
				Console.WriteLine("Bad choice, dummy");
				Environment.Exit(0);
			}

			IConsoleFactory chosenFactory = factories[gameChoice - 1];
			IGameBoard board = chosenFactory.CreateBoard();
			IConsoleView view = chosenFactory.CreateView();

			// Let's play!
			while (!board.IsFinished) {
				Console.WriteLine(view.BoardToString(board));

				Console.WriteLine();
				Console.WriteLine("Possible moves:");
				IEnumerable<IGameMove> possMoves = board.GetPossibleMoves();
				Console.WriteLine(string.Join(", ", possMoves.Select(view.MoveToString)));

				Console.WriteLine($"It is {view.PlayerToString(board.CurrentPlayer)}'s turn.");
				Console.WriteLine("Enter a command: ");
				string input = Console.ReadLine() ?? "quit";

				if (input.StartsWith("move")) {
					IGameMove toApply = view.ParseMove(input.Substring(5));
					IGameMove? foundMove = possMoves.SingleOrDefault(toApply.Equals);
					if (foundMove == null) {
						Console.WriteLine("Sorry, that move is invalid.");
					}
					else {
						board.ApplyMove(foundMove);
					}
				}
				else if (input.StartsWith("undo")) {
					if (!int.TryParse(input.Split(' ')[1], out int undoCount)) {
						undoCount = 1;
					}
					for (int i = 0; i < undoCount && board.MoveHistory.Count > 0; i++) {
						board.UndoLastMove();
					}
				}
				else if (input.StartsWith("history")) {
					Console.WriteLine("Move history:");
					Console.WriteLine(string.Join(Environment.NewLine,
						board.MoveHistory.Reverse().Select(
							m => $"{view.PlayerToString(m.Player)}: {view.MoveToString(m)}")));
				}
				else if (input.StartsWith("advantage")) {
					var adv = board.CurrentAdvantage;
					if (adv.Player == 0) {
						Console.WriteLine("No player has an advantage.");
					}
					else {
						Console.WriteLine($"{view.PlayerToString(adv.Player)} has an advantage of {adv.Advantage}.");
					}
				}
				else if (input == "quit") {
					return;
				}

				Console.WriteLine();
				Console.WriteLine();
			}
		}

		private static Assembly? CurrentDomain_AssemblyResolve(object? sender, ResolveEventArgs args) {
			// Search the "games" folder for the target assembly.
			var name = new AssemblyName(args.Name).Name + ".dll";
			var path = Path.Combine(AppContext.BaseDirectory, "games", name);
			return File.Exists(path) ? Assembly.LoadFrom(path) : null;
		}
	}
}