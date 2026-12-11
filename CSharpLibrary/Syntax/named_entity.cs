//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule named-entity
	//

	[DataContract]
	public class	named_entity : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule named-entity
		public enum production_kind : ushort	// enumerated production(s) of syntax rule named-entity
		{
			g_named_entity_1 = 1,	// named-entity-target named-entity-part-list-optional

		};
		#endregion
		#region production markers associated with the syntax rule named-entity

		// markers associated with production: named-entity -> named-entity-target named-entity-part-list-optional

		public enum production_marker_1 : ushort
		{
			m_named_entity_target,
			m_named_entity_part_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule named-entity

		// Constructor declaration(s) associated with production(s) of syntax rule named-entity

		//
		// Constructor associated with the following production(s)
		// named-entity -> named-entity-target named-entity-part-list-optional

		//

		public named_entity (named_entity_target p_named_entity_target, named_entity_part_list_optional p_named_entity_part_list_optional) : base ((uint) ProductionID._named_entity_ID, (uint) production_kind.g_named_entity_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_named_entity_target = p_named_entity_target;
			children[1] = m_named_entity_part_list_optional = p_named_entity_part_list_optional;
		}

		public named_entity () { }

		// Copy constructor

		public named_entity (named_entity p_named_entity) : base (p_named_entity.id, p_named_entity.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_named_entity.appInfo;
			switch ((production_kind) p_named_entity.kind)
			{
				case production_kind.g_named_entity_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_named_entity_target = (p_named_entity.m_named_entity_target != null) ? new named_entity_target (p_named_entity.m_named_entity_target) : null) != null) m_named_entity_target.parent = this;
					if ((children [1] = m_named_entity_part_list_optional = (p_named_entity.m_named_entity_part_list_optional != null) ? new named_entity_part_list_optional (p_named_entity.m_named_entity_part_list_optional) : null) != null) m_named_entity_part_list_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "named_entity" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new named_entity (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_named_entity_target?.Dispose ();
			m_named_entity_part_list_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule named-entity

		// Content changing function(s) associated with production(s) of syntax rule named-entity

		//
		// Content changing function associated with following production(s)
		// named-entity -> named-entity-target named-entity-part-list-optional

		//

		public void change(named_entity_target p_named_entity_target, named_entity_part_list_optional p_named_entity_part_list_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_entity_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_named_entity_target = p_named_entity_target;
			children [1] = m_named_entity_part_list_optional = p_named_entity_part_list_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule named-entity
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_named_entity_target != null) && m_named_entity_target.checkInclusion (element) ||
				(m_named_entity_part_list_optional != null) && m_named_entity_part_list_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule named-entity

		//
		// emit production tree node associated with any production of syntax rule named-entity
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_named_entity_1:
					// emit syntax tree node associated with production
					// named-entity: named-entity-target named-entity-part-list-optional

					s += m_named_entity_target.Emit (depth - 1);
					s += " ";
					s += m_named_entity_part_list_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule named-entity
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "named_entity (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_named_entity_1:
					// emit syntax tree node associated with production
					// named-entity: named-entity-target named-entity-part-list-optional

					s += m_named_entity_target.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_named_entity_part_list_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule named-entity

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule named-entity with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			named_entity.production_kind kind = (named_entity.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case named_entity.production_kind.g_named_entity_1:
					// traverse syntax tree node associated with production
					// named-entity: named-entity-target named-entity-part-list-optional

						m_named_entity_target.Visit (visitor, appData);
						m_named_entity_part_list_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_named_entity_target?.reparent (this);
			m_named_entity_part_list_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule named-entity
		//

		public void _init ()
		{
			m_named_entity_target = null;
			m_named_entity_part_list_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule named-entity

		// counter of all nodes associated with syntax rule named-entity
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule named-entity
		[DataMember (Name = "m_named_entity_target")] public named_entity_target m_named_entity_target { get; private set; }
		[DataMember (Name = "m_named_entity_part_list_optional")] public named_entity_part_list_optional m_named_entity_part_list_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule named-entity

		// delegate function (callback) prototype associated with syntax rule named-entity
		public delegate bool named_entity_Callback (SyntaxTreeCallbackReason reason, named_entity.production_kind kind, named_entity p_named_entity);

		// event associated with syntax rule named-entity
		public event named_entity_Callback named_entity_Event;

		// event trigger associated with syntax rule named-entity
		public bool Raise_named_entity_Event (SyntaxTreeCallbackReason reason, named_entity.production_kind kind, named_entity p_named_entity)
		{
			bool? status = named_entity_Event?.Invoke (reason, kind, p_named_entity);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule named-entity
		//
		// traverse syntax tree node associated with any production of syntax rule named-entity
		//

		public void Traverse (named_entity p_named_entity)
		{
			if (p_named_entity.isLocked())
				return;
			p_named_entity.dolock();
			named_entity.production_kind kind = (named_entity.production_kind) p_named_entity.kind;
			p_named_entity.turn_reset ();
			if (Raise_named_entity_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_named_entity))
			switch (kind)
			{
				case named_entity.production_kind.g_named_entity_1:
					// traverse syntax tree node associated with production
					// named-entity: named-entity-target named-entity-part-list-optional

					if (Raise_named_entity_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity))
						Traverse (p_named_entity.m_named_entity_target);
					p_named_entity.turn_inc ();
					if (Raise_named_entity_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity))
						Traverse (p_named_entity.m_named_entity_part_list_optional);
					p_named_entity.turn_inc ();
					Raise_named_entity_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity);
				break;
			}
			Raise_named_entity_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_named_entity);
			p_named_entity.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule named-entity
		//

		public void TraverseCommon (named_entity p_named_entity)
		{
			named_entity.production_kind kind = (named_entity.production_kind) p_named_entity.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_named_entity))
			switch (kind)
			{
				case named_entity.production_kind.g_named_entity_1:
					// traverse syntax tree node associated with production
					// named-entity: named-entity-target named-entity-part-list-optional

						TraverseCommon (p_named_entity.m_named_entity_target);
						TraverseCommon (p_named_entity.m_named_entity_part_list_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_named_entity);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule named-entity

		//
		// create syntax tree node associated with production
		// named-entity: named-entity-target named-entity-part-list-optional

		//

		public named_entity named_entity_1 (named_entity_target p_named_entity_target, named_entity_part_list_optional p_named_entity_part_list_optional)
		{
			named_entity p_named_entity_ref = new named_entity(p_named_entity_target, p_named_entity_part_list_optional);
			p_named_entity_target.parent = p_named_entity_ref;
			p_named_entity_part_list_optional.parent = p_named_entity_ref;
			Raise_named_entity_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_entity.production_kind.g_named_entity_1, p_named_entity_ref);
			return p_named_entity_ref;
		}
		#endregion
	};
}
