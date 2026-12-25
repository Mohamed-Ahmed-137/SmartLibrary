using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Reservations
{
    public class Reservation : IReportable
    {
        private static int _nextId = 1;
        internal static void SetNextId(int id)
        {
            if (id < 1)
                throw new LibraryException("Invalid id");
            _nextId = id;
        }
        private LibraryItem _item;
        private Member _member;
        public int Id { get; }
        public DateTime CreatedAt { get; }
        public bool IsReady { get; private set; }
        public DateTime ReadyUntil { get; private set; }

        public LibraryItem Item
        {
            get => _item;
            private set
            {
                if (value == null)
                    throw new LibraryException("That is not an item");
                _item = value;
            }
        }

        public Member Member
        {
            get => _member;
            private set
            {
                if (value == null)
                    throw new LibraryException("Reservation must be made by a member");
                _member = value;
            }
        }

        public Reservation(LibraryItem item, Member member, DateTime now)
        {
            Id = _nextId;
            _nextId++;
            Item = item;
            Member = member;
            CreatedAt = now;
            IsReady = false;
        }

        public void MarkReady(DateTime now, int holdDays)
        {
            if (holdDays <= 0)
                throw new LibraryException("Hold days must be greater than zero");
            IsReady = true;
            ReadyUntil = now.AddDays(holdDays);
        }

        public bool IsExpired(DateTime now)
        {
            return IsReady && now > ReadyUntil;
        }

        public override string ToString()
        {
            string state = IsReady ? "Ready until " + ReadyUntil.ToString("yyyy-MM-dd") : "Waiting";
            return $"Reservation #{Id}: {Member.Name} -> {Item.Title} ({state})";
        }

        public string GetReportLine()
        {
            string state = IsReady ? "READY" : "waiting";
            return $"{Member.Name} -> {Item.Title} ({state})";
        }
        internal void RestoreReady(DateTime readyUntil)
        {
            IsReady = true;
            ReadyUntil = readyUntil;
        }

    }
}
