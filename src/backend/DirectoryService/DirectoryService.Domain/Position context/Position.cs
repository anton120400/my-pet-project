using System;
using System.Collections.Generic;
using System.Text;
using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Position_context
{
    public class Position
    {
        public Guid Id { get; }
        public PositionName Name { get; private set; }
        public PositionDescription Description { get; }
        public DateTime? DeletedAt { get; private set; }
        public bool IsActive => DeletedAt is null;
        public DateTime CreatedAt { get; }
        private DateTime? _updatedAt;
        public DateTime UpdatedAt
        {
            get => _updatedAt ?? CreatedAt;
            private set => _updatedAt = value;
        }
        private Position(Guid id, PositionName name, PositionDescription description)
        {
            Id = id;
            Name = name;
            Description = description;
            DateTime now = DateTime.UtcNow;
            
            CreatedAt = now;
        }
        internal static Position Create(Guid id, string name, string description)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Индентификатор должности не должен быть пустым.", 
                    nameof(id));
            }
            PositionName validName = PositionName.Create(name);
            PositionDescription validDescription =
        PositionDescription.Create(description);

             return new Position(id,validName,validDescription);
        }

        internal void Rename(PositionName name)
        {
            EnsureActive();
            Name = name;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Archive()
        {
            EnsureActive();
            DeletedAt = DateTime.UtcNow;
            UpdatedAt = DeletedAt.Value;
        }

        internal void EnsureActive()
        {
            if (!IsActive)
                throw new InvalidOperationException("Архивированную должность нельзя изменять.");
        }
    }
}
