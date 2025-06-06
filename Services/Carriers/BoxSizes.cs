using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using TorreControl.Models;

namespace TorreControl.Services
{
    public static class BoxSizes
    {
        public static readonly BoxDimensions DEFAULT = new BoxDimensions(0, 0, 0, 0);           // new { height = "", lenght = "", width = "" };
        public static readonly BoxDimensions M1 = new BoxDimensions(17, 16.5, 18, 2);           //new { height = "17", lenght = "16.5", width = "18" };
        public static readonly BoxDimensions M2 = new BoxDimensions(9.5, 16.5, 18, 1);          //new { height = "9.5", lenght = "16.5", width = "18" };
        public static readonly BoxDimensions MINIBOX = new BoxDimensions(27, 16, 20, 8);        //new { height = "27", lenght = "16", width = "20" };
        public static readonly BoxDimensions SMALLBOX = new BoxDimensions(30, 27.2, 35.2, 16);  //new { height = "30", lenght = "27.2", width = "35.2" };
        public static readonly BoxDimensions MEDIUMBOX = new BoxDimensions(30, 42, 42, 30);     //new { height = "30", lenght = "42", width = "42" };
    }

    public class BoxDimensions
    {
        public double height { get; set; }
        public double lenght { get; set; }
        public double width { get; set; }

        public double volume { get; set; }
        public decimal totalWeight { get; set; }

        public BoxDimensions(double height, double lenght, double width, decimal totalWeight)
        {
            this.height = height;
            this.lenght = lenght;
            this.width = width;

            this.volume = (height * lenght * width);

            this.totalWeight = totalWeight;
        }
    }

}