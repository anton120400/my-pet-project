using System;
using System.Collections.Generic;
using System.Text;
using DirectoryService.Domain.ValueObjects;
namespace DirectoryService.Domain.Department_context
{
   
        
    public class Department
    {
        public Guid Id { get; }
        public DepartmentName Name { get; private set; }
        public DepartmentIdentifier Identifier { get; private set; }
        public Guid? ParentId { get; private set; }
        public DepartmentPath Path { get; private set; }
        public short Depth => Path.Depth;
        public DateTime? DeletedAt { get; private set; }
        public bool IsActive => DeletedAt is null;
        public DateTime CreatedAt { get; }
        private DateTime? _updatedAt;
        public DateTime UpdatedAt
        {
            get => _updatedAt ?? CreatedAt;
            private set => _updatedAt = value;
        }
        private Department(Guid id, DepartmentName name, DepartmentIdentifier identifier, Guid? parentId, DepartmentPath path)
        {
            Id = id;
            Name = name;
            Identifier = identifier;
            ParentId = parentId;
            Path = path;

            DateTime now = DateTime.UtcNow;
            CreatedAt = now;
        }
        public static Department Create(Guid id, string name, string identifier, Department? parent)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                "Идентификатор подразделения не должен быть пустым.",
                nameof(id));
            }
            DepartmentName validName = DepartmentName.Create(name);
            DepartmentIdentifier validIdentifier =
                DepartmentIdentifier.Create(identifier);

            var path = parent is null
                ? DepartmentPath.CreateRoot(validIdentifier)
                : parent.Path.Append(validIdentifier);

            return new Department(id, validName, validIdentifier, parent?.Id, path);
        }

        public void Update(DepartmentName name, DepartmentIdentifier identifier)
        {
            EnsureActive();
            Name = name;
            Identifier = identifier;
            MarkChanged();
        }

        internal void SetHierarchy(Guid? parentId, DepartmentPath path)
        {
            EnsureActive();
            ParentId = parentId;
            Path = path;
            MarkChanged();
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
                throw new InvalidOperationException("Архивированное подразделение нельзя изменять.");
        }

        internal void MarkChanged() => UpdatedAt = DateTime.UtcNow;
    }
}
