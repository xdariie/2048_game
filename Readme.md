This project is a desktop implementation of the classic 2048 game written in C# using the 
raylib-cs graphics library.
The goal of the game is to combine tiles with the same values by moving them in four 
directions (left, right, up, down) in order to reach the 2048 tile. The player gains 
points when tiles merge. The game ends when no moves are possible.

Colors.cs is responsible for all visual color definitions used in the game. It contains 
the background color, board color, user interface text colors, and specific colors 
assigned to each tile value.

Board.cs manages the game grid, tile movement, merging rules, random tile generation. 
The board is stored as a two-dimensional array of integers, where zero represents an 
empty tile.
The Move method processes movement in all four directions using a mapping function, 
which allows the same sliding and merging logic to be reused. The SlideAndMerge method 
removes zeros, merges adjacent equal values once per move, updates the score, and fills 
remaining spaces with zeros. The SpawnRandomTile method adds a new tile (2 or 4) in a 
random empty cell.
The class also includes methods to check whether moves are still possible and whether 
a tile with a specific value has been reached. Additionally, it contains the Draw method, 
which renders the board and tiles using raylib. Board.cs represents the main algorithmic 
component of the project.

Game.cs controls the overall game flow and connects user input with the board logic. It 
defines configuration constants such as grid size, tile size, spacing, and calculates 
the screen dimensions dynamically.
The Init method resets the game state, creates a new board, clears it, and spawns the 
initial tiles. The Update method handles keyboard input, processes movement, updates 
the score, spawns new tiles after valid moves, and checks for win or game over conditions. 
The Draw method renders the board, score, instructions, and displays overlay panels for 
win and game over states.

Program.cs is the entry point of the application. It initializes the game, creates the 
window, and runs the main game loop.
Inside the loop, it calls Game.Update to process input and update the game state, and 
Game.Draw to render the current frame. It also clears the screen each frame and sets the 
frame rate to 60 FPS.