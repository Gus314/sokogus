using Sisyphus.Entities;
using Sisyphus.Utilities;

namespace Sisyphus.Levels
{
    public class LevelLoader
    {
        public Board LoadLevel(string filePath)
        {
            var lines = System.IO.File.ReadAllLines(filePath);
            var board = new Board(lines.Length, lines[0].Length);
            var teleporters = new List<Teleporter>();
            var destinations = new List<Destination>();
            var portals = new List<Portal>();

            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    char c = lines[y][x];
                    var coord = new Coordinate(y, x);
                    // Convert character to appropriate entity and add to board
                    switch (c)
                    {
                        // TODO: Remove duplicate character specification here.
                        case '.':
                            // Floor, do nothing
                            break;
                        case '#':
                            board.PlaceEntity(coord, new Wall());
                            break;
                        case 'E':
                            board.PlaceEntity(coord, new Exploder());
                            break;
                        case 'B':
                            board.PlaceEntity(coord, new Boulder());
                            break;
                        case 'R':
                            board.PlaceEntity(coord, new Rotator());
                            break;
                        case 'I':
                            board.PlaceEntity(coord, new Ice());
                            break;
                        case 'g':
                            board.PlaceEntity(coord, new Goal());
                            break;
                        case 'F':
                            board.PlaceEntity(coord, new Fire());
                            break;
                        case '~':
                            board.PlaceEntity(coord, new Water());
                            break;
                        case '>':
                            board.PlaceEntity(coord, new Conveyor(Direction.Right));
                            break;
                        case '<':
                            board.PlaceEntity(coord, new Conveyor(Direction.Left));
                            break;
                        case '^':
                            board.PlaceEntity(coord, new Conveyor(Direction.Up));
                            break;
                        case 'v':
                            board.PlaceEntity(coord, new Conveyor(Direction.Down));
                            break;
                        case 'D':
                            board.PlaceEntity(coord, new Destination());
                            // Get all entities at this position, check which are 
                            // destinations and add those.
                            var entitiesAtCoord = board.GetEntitiesAt(coord);
                            foreach (var entity in entitiesAtCoord)
                            {
                                if (entity is Destination destination)
                                {
                                    destinations.Add(destination);
                                }
                            }
                            break;
                        case 'T':
                            board.PlaceEntity(coord, new Teleporter());
                            entitiesAtCoord = board.GetEntitiesAt(coord);
                            foreach (var entity in entitiesAtCoord)
                            {
                                if (entity is Teleporter teleporter)
                                {
                                    teleporters.Add(teleporter);
                                }
                            }
                            break;
                        case 'P':
                            board.PlaceEntity(coord, new Portal());
                            entitiesAtCoord = board.GetEntitiesAt(coord);
                            foreach (var entity in entitiesAtCoord)
                            {
                                if (entity is Portal portal)
                                {
                                    portals.Add(portal);
                                }
                            }
                            break;
                        case '@':
                            board.PlaceEntity(coord, board.player);
                            break;
                        default:
                            throw new System.Exception($"Unknown character '{c}' at ({x}, {y})");
                    }
                }
            }

            // Pair teleporters with their destinations
            for (int i = 0; i < teleporters.Count && i < destinations.Count; i++)
            {
                teleporters[i].RegisterDestination(destinations[i]);
            }
            teleporters.Clear();
            destinations.Clear();

            // Pair portals with each other in a circular manner        
            for (int i = 0; i < portals.Count - 1; i += 2)
            {
                portals[i].RegisterPortalPair(portals[(i + 1) % portals.Count]);
            }
            portals.Clear();

            return board;
        }
    }
}