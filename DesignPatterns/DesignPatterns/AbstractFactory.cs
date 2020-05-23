using System;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadAbstractFactory()
        {
            IBuildingFactory houseFactory = new HouseFactory();
            IBuildingFactory garageFactory = new GarageFactory();

            ISpace houseRoom = houseFactory.CreateSpace(3);
            IEntrance houseDoor = houseFactory.CreateEntrance(1, 2);
            ISpace housePit = houseFactory.CreatePit(1); // return null, house does not have a pit

            ISpace garageRoom = garageFactory.CreateSpace(5);
            IEntrance garageGate = garageFactory.CreateEntrance(5, 4);
            ISpace garagePit = garageFactory.CreatePit(1);

            int houseRoomHeight = houseRoom.Height();
            int houseDoorSize = houseDoor.Size();

            int garageRoomHeight = garageRoom.Height();
            int garageGateSize = garageGate.Size();
            int garagePitHeight = garagePit.Height();
            Close();
        }
    }

    public interface IBuildingFactory
    {
        ISpace CreateSpace(int x);
        IEntrance CreateEntrance(int x, int y);
        ISpace CreatePit(int x);
    }

    public interface ISpace
    {
        int Height();
    }

    public interface IEntrance
    {
        int Size();
    }

    public class HouseFactory : IBuildingFactory
    {
        public ISpace CreateSpace(int x)
        {
            return new Room(x);
        }
        public IEntrance CreateEntrance(int x, int y)
        {
            return new Door(x, y);
        }
        public ISpace CreatePit(int x)
        {
            return null;
        }
    }

    public class GarageFactory : IBuildingFactory
    {
        public ISpace CreateSpace(int x)
        {
            return new Room(x);
        }
        public IEntrance CreateEntrance(int x, int y)
        {
            return new Gate(x, y);
        }
        public ISpace CreatePit(int x)
        {
            return new Room(x);
        }
    }

    public class Room : ISpace
    {
        int x;
        public Room(int x)
        {
            this.x = x;
        }

        public int Height()
        {
            return x;
        }
    }

    public class Door : IEntrance
    {
        int x, y;
        public Door(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public int Size()
        {
            return x * y;
        }
    }

    public class Gate : IEntrance
    {
        int x, y;
        public Gate(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public int Size()
        {
            return x * y + 10;
        }
    }

}
