//------------------------------------------------------------------------------
// <copyright file="Table.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        public Table(int number)
        {
            this.number = number;
        }
        private int number;
        public int Number
        {
            get {return number; } set {number = value; }
        }

        private bool isOccupied;
        public bool IsOccupied
        {
            get {return isOccupied; }
        }

        private ArrayList order = new ArrayList();
        public ArrayList Order
        {
            get {return order; }
        }

        public bool HasOrders()
        {
            return this.order.Count > 0;
        }

        public void Occupy()
        {
            isOccupied = true;
        }

        public void Free()
        {
            isOccupied = false;
            order.Clear();
        }

        public void AddToOrder(Dish dish)
        {
            order.Add(dish);
        }

        public double GetTotal(List<Dish> order)
        {
            double suma = 0;

            foreach (Dish dish in order)
            {
                suma += dish.Price;
            }

            return suma;
        }
    }
}