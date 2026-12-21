/*
Title:
Add teleporters

Context:
Add a teleporter and destination entity. Only one may exist per board.

In Scope:
1. Add a teleporter entity.
2. Add a destination entity.
3. Ensure only one teleporter and one destination can exist per board.
4. When a player or boulder moves onto a teleporter, they are instantly moved to the destination.

Out of Scope:

Dependencies:

Acceptance Criteria:
1. A teleporter and destination can be placed on the board.
2. Only one teleporter and one destination can exist per board.
3. Using the teleporter moves the player to the destination.
4. Undo works correctly after the player uses the teleporter.
5. Using the teleporter with a boulder moves the boulder to the destination.
6. Undo works correctly after using the teleporter with a boulder.
*/

using System;
using SokoGus.Entities;
namespace SokoGus.Entities
{

    public class Destination : Entity
    {
        public override ConsoleColor Color => ConsoleColor.Blue;
        public override char Representation => 'D';

        public override bool IsPushable => false;

        public override bool CanEnter => true;
        public override uint Depth => 0;
        public override void OnContact(Entity other)
        {
            base.OnContact(other);
        }
    }
}