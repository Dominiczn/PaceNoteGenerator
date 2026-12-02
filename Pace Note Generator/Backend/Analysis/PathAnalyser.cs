using Pace_Note_Generator.Backend.Utils;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Pace_Note_Generator.Backend.Analysis
{
    public class PathAnalyser
    {
        public List<Node> NodeList { private set; get; }

        public PathAnalyser(List<Node> nodeList)
        {
            NodeList = new List<Node>(nodeList);
        }
        public List<Pacenote> AnalysePath()
        {
            List<Pacenote> pacenotes = new List<Pacenote>();
            List<List<Node>> allGroups = GroupCorners();

            foreach (List<Node> nodes in allGroups)
            {
                Pacenote pacenote = ClassifyCorner(nodes, allGroups);
                if (pacenote.CornerSeverity == CornerSeverity.Straight)
                {
                    pacenote.StraightLength = RoundStraightLength(CalculateStraightLength(nodes));
                }

                pacenotes.Add(pacenote);
            }

            return pacenotes;
        }

        private int RoundStraightLength(double length)
        {
            if (length <= 500) { return (int)(Math.Round(length / 50) * 50); }
            else { return (int)(Math.Round(length /100) * 100); }
        }
        

        public List<List<Node>> GroupCorners()
        {
            List<List<Node>> allGroups = new List<List<Node>>();
            GroupCornersRecursive(allGroups);
            return allGroups;
        }

        //Groups nodes on a route into left corners, right corners, and straights
        //TODO: last few nodes get cut off if number of nodes in list isnt multiple of 3. FIX IT
        private void GroupCornersRecursive(List<List<Node>> allGroups)
        {
            if (NodeList.Count < 3) { return; }

            List<Node> group = new List<Node>();
            Direction nodesGroupDirection = Geomath.CalculateNodesDirection(NodeList[0], NodeList[1], NodeList[2]);
            NodeList[1].Direction = nodesGroupDirection;
            group.Add(NodeList[1]);

            for (int i = 2; i < NodeList.Count; i++)
            {
                if (i < NodeList.Count - 2)
                {
                    Direction nodesDirection = Geomath.CalculateNodesDirection(NodeList[i - 1], NodeList[i], NodeList[i + 1]);
                    if ( nodesDirection != nodesGroupDirection ) { break; }

                    NodeList[i].Direction = nodesDirection;
                    group.Add(NodeList[i]);
                }
            }

            allGroups.Add(group);
            NodeList.RemoveRange(0, group.Count);

            GroupCornersRecursive(allGroups);
        }

        //Helper method that joins direction and severity classification into 1
        private Pacenote ClassifyCorner(List<Node> corner, List<List<Node>> allCorners)
        {
            Pacenote pacenote = new Pacenote();

            if (corner.Count == 2 && corner[0].Direction != Direction.Straight) { corner = Add1ForwardsNodeToCorner(corner, allCorners); }
            else if (corner.Count == 1 && corner[0].Direction != Direction.Straight) { corner = Add1ForwardsAnd1BackwardsNodeToCorner(corner, allCorners); }

            if (corner.Count < 3) { pacenote.CornerSeverity = CornerSeverity.Straight; pacenote.Direction = Direction.Straight; }
            else
            {
                pacenote = CalculateCornerSeverity(corner);
                pacenote.Direction = CalculateCornerDirection(corner);
            }

            return pacenote;
        }

        private Direction CalculateCornerDirection(List<Node> corner)
        {
            return corner[1].Direction;
        }

        //decides what pacenote to give each group of nodes grouped by corner
        private Pacenote CalculateCornerSeverity(List<Node> corner)
        {
            Pacenote pacenote = new Pacenote();
            
            if (corner[1].Direction == Direction.Straight) { pacenote.CornerSeverity = CornerSeverity.Straight; }
            else
            {
                double highestSpeed = 0;
                for (int i = 1; i < corner.Count - 1; i++)
                {
                    int currentSpeed = Geomath.CalculateCorneringSpeed(corner[i - 1], corner[i], corner[i + 1]);

                    if (currentSpeed > highestSpeed) { highestSpeed = currentSpeed; }
                }

                pacenote.CornerSeverity = Geomath.ClassifyCornerSeverity(highestSpeed);
            }

            return pacenote;
        }

        //adds the last node of the previous group to the start of the current one
        private List<Node> Add1ForwardsNodeToCorner(List<Node> corner, List<List<Node>> allCorners)
        {
            int cornerIndexInAllCorners = 0;
            for (int i = 0; i < allCorners.Count - 1; i++)
            {
                if (allCorners[i] == corner) { cornerIndexInAllCorners = i; break; }
            }

            if (cornerIndexInAllCorners > 0 && cornerIndexInAllCorners < allCorners.Count)
            {
                corner.Add( allCorners[cornerIndexInAllCorners + 1].First());
            }

            else { Console.WriteLine("Corner is at the edge"); }

            return corner;
        }

        private List<Node> Add1ForwardsAnd1BackwardsNodeToCorner(List<Node> corner, List<List<Node>> allCorners)
        {
            int cornerIndexInAllCorners = 0;
            for (int i = 0; i < allCorners.Count - 1; i++)
            {
                if (allCorners[i] == corner) { cornerIndexInAllCorners = i; break; }
            }

            if (cornerIndexInAllCorners > 0 && cornerIndexInAllCorners < allCorners.Count)
            {
                corner.Add(allCorners[cornerIndexInAllCorners + 1].First());
                corner.Insert(0, allCorners[cornerIndexInAllCorners - 1].Last());
            }

            //else { Console.WriteLine("Corner is at the edge"); }

            return corner;
        }
        
        //calculates the length of a straight by adding up the individual distances between all nodes in the straight
        public double CalculateStraightLength(List<Node> straightNodes)
        {
            double distance = 0;
            for (int i = 1; i < straightNodes.Count; i++)
            {
                distance += Geomath.GetDistance(straightNodes[i - 1], straightNodes[i]);
            }

            return distance;
        }
        
    }
}
