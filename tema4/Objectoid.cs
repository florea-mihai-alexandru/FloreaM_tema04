using ConsoleApp3;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tema4
{
    class Objectoid
    {
        private bool visibility;
        private Color color;
        private List<Vector3> coordList;

        private const int GRAVITY_OFFSET = 1;

        private Randomizer rando;
        public Objectoid(bool gravity)
        {
            rando = new Randomizer();
            
            visibility = true;
            color = rando.RandomColor();

            coordList = new List<Vector3>();
            int size_offset = rando.RandomInt(3, 7);

            int height_offset = rando.RandomInt(40, 70);
            int radial_offset = rando.RandomInt(5, 15);

            //Console.Write(size_offset.ToString()+" "+  height_offset.ToString()+"- "+ radial_offset.ToString()+"\n");
            
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
        }

        public void UpdatePosition(bool gravity_status)
        {
            if (gravity_status && visibility && !GroundCollisionDetected())
            {
                for (int i = 0; i < coordList.Count; i++)
                {
                    coordList[i] = new Vector3(coordList[i].X, coordList[i].Y - GRAVITY_OFFSET, coordList[i].Z);
                }
            }
        }

        public void Draw()
        {
            if (visibility)
            { 
                GL.Color3(color);
                GL.Begin(PrimitiveType.QuadStrip);
                foreach (var coord in coordList)
                {
                    GL.Vertex3(coord);
                }
                GL.End();
            }
        }

        public void ToggleVisibility()
        {
            visibility = !visibility;
        }

        public bool GroundCollisionDetected()
        {
            foreach (var coord in coordList)
            {
                if (coord.Y <= 0 )
                {
                    return true;
                }
            }
            return false;
        }
    }
}
