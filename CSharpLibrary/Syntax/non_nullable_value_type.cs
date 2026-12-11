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
	// class associated with syntax rule non-nullable-value-type
	//

	[DataContract]
	public class	non_nullable_value_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule non-nullable-value-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule non-nullable-value-type
		{
			g_non_nullable_value_type_1 = 1,	// struct-type

			g_non_nullable_value_type_2 = 2,	// enum-type

		};
		#endregion
		#region production markers associated with the syntax rule non-nullable-value-type

		// markers associated with production: non-nullable-value-type -> struct-type

		public enum production_marker_1 : ushort
		{
			m_struct_type,
			final
		};

		// markers associated with production: non-nullable-value-type -> enum-type

		public enum production_marker_2 : ushort
		{
			m_enum_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule non-nullable-value-type

		// Constructor declaration(s) associated with production(s) of syntax rule non-nullable-value-type

		//
		// Constructor associated with the following production(s)
		// non-nullable-value-type -> struct-type

		//

		public non_nullable_value_type (struct_type p_struct_type) : base ((uint) ProductionID._non_nullable_value_type_ID, (uint) production_kind.g_non_nullable_value_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_struct_type = p_struct_type;
		}

		//
		// Constructor associated with the following production(s)
		// non-nullable-value-type -> enum-type

		//

		public non_nullable_value_type (enum_type p_enum_type) : base ((uint) ProductionID._non_nullable_value_type_ID, (uint) production_kind.g_non_nullable_value_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_enum_type = p_enum_type;
		}

		public non_nullable_value_type () { }

		// Copy constructor

		public non_nullable_value_type (non_nullable_value_type p_non_nullable_value_type) : base (p_non_nullable_value_type.id, p_non_nullable_value_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_non_nullable_value_type.appInfo;
			switch ((production_kind) p_non_nullable_value_type.kind)
			{
				case production_kind.g_non_nullable_value_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_struct_type = (p_non_nullable_value_type.m_struct_type != null) ? new struct_type (p_non_nullable_value_type.m_struct_type) : null) != null) m_struct_type.parent = this;
					break;
				case production_kind.g_non_nullable_value_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_enum_type = (p_non_nullable_value_type.m_enum_type != null) ? new enum_type (p_non_nullable_value_type.m_enum_type) : null) != null) m_enum_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "non_nullable_value_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new non_nullable_value_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_struct_type?.Dispose ();
			m_enum_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule non-nullable-value-type

		// Content changing function(s) associated with production(s) of syntax rule non-nullable-value-type

		//
		// Content changing function associated with following production(s)
		// non-nullable-value-type -> struct-type

		//

		public void change(struct_type p_struct_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_nullable_value_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_struct_type = p_struct_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-nullable-value-type -> enum-type

		//

		public void change(enum_type p_enum_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_nullable_value_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_enum_type = p_enum_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule non-nullable-value-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_struct_type != null) && m_struct_type.checkInclusion (element) ||
				(m_enum_type != null) && m_enum_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule non-nullable-value-type

		//
		// emit production tree node associated with any production of syntax rule non-nullable-value-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_non_nullable_value_type_1:
					// emit syntax tree node associated with production
					// non-nullable-value-type: struct-type

					s += m_struct_type.Emit (depth - 1);
				break;
				case production_kind.g_non_nullable_value_type_2:
					// emit syntax tree node associated with production
					// non-nullable-value-type: enum-type

					s += m_enum_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule non-nullable-value-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "non_nullable_value_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_non_nullable_value_type_1:
					// emit syntax tree node associated with production
					// non-nullable-value-type: struct-type

					s += m_struct_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_nullable_value_type_2:
					// emit syntax tree node associated with production
					// non-nullable-value-type: enum-type

					s += m_enum_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule non-nullable-value-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule non-nullable-value-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			non_nullable_value_type.production_kind kind = (non_nullable_value_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case non_nullable_value_type.production_kind.g_non_nullable_value_type_1:
					// traverse syntax tree node associated with production
					// non-nullable-value-type: struct-type

						m_struct_type.Visit (visitor, appData);
				break;
				case non_nullable_value_type.production_kind.g_non_nullable_value_type_2:
					// traverse syntax tree node associated with production
					// non-nullable-value-type: enum-type

						m_enum_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_struct_type?.reparent (this);
			m_enum_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule non-nullable-value-type
		//

		public void _init ()
		{
			m_struct_type = null;
			m_enum_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule non-nullable-value-type

		// counter of all nodes associated with syntax rule non-nullable-value-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule non-nullable-value-type
		[DataMember (Name = "m_struct_type")] public struct_type m_struct_type { get; private set; }
		[DataMember (Name = "m_enum_type")] public enum_type m_enum_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule non-nullable-value-type

		// delegate function (callback) prototype associated with syntax rule non-nullable-value-type
		public delegate bool non_nullable_value_type_Callback (SyntaxTreeCallbackReason reason, non_nullable_value_type.production_kind kind, non_nullable_value_type p_non_nullable_value_type);

		// event associated with syntax rule non-nullable-value-type
		public event non_nullable_value_type_Callback non_nullable_value_type_Event;

		// event trigger associated with syntax rule non-nullable-value-type
		public bool Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason reason, non_nullable_value_type.production_kind kind, non_nullable_value_type p_non_nullable_value_type)
		{
			bool? status = non_nullable_value_type_Event?.Invoke (reason, kind, p_non_nullable_value_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule non-nullable-value-type
		//
		// traverse syntax tree node associated with any production of syntax rule non-nullable-value-type
		//

		public void Traverse (non_nullable_value_type p_non_nullable_value_type)
		{
			if (p_non_nullable_value_type.isLocked())
				return;
			p_non_nullable_value_type.dolock();
			non_nullable_value_type.production_kind kind = (non_nullable_value_type.production_kind) p_non_nullable_value_type.kind;
			p_non_nullable_value_type.turn_reset ();
			if (Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_non_nullable_value_type))
			switch (kind)
			{
				case non_nullable_value_type.production_kind.g_non_nullable_value_type_1:
					// traverse syntax tree node associated with production
					// non-nullable-value-type: struct-type

					if (Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_nullable_value_type))
						Traverse (p_non_nullable_value_type.m_struct_type);
					p_non_nullable_value_type.turn_inc ();
					Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_nullable_value_type);
				break;
				case non_nullable_value_type.production_kind.g_non_nullable_value_type_2:
					// traverse syntax tree node associated with production
					// non-nullable-value-type: enum-type

					if (Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_nullable_value_type))
						Traverse (p_non_nullable_value_type.m_enum_type);
					p_non_nullable_value_type.turn_inc ();
					Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_nullable_value_type);
				break;
			}
			Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_non_nullable_value_type);
			p_non_nullable_value_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule non-nullable-value-type
		//

		public void TraverseCommon (non_nullable_value_type p_non_nullable_value_type)
		{
			non_nullable_value_type.production_kind kind = (non_nullable_value_type.production_kind) p_non_nullable_value_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_non_nullable_value_type))
			switch (kind)
			{
				case non_nullable_value_type.production_kind.g_non_nullable_value_type_1:
					// traverse syntax tree node associated with production
					// non-nullable-value-type: struct-type

						TraverseCommon (p_non_nullable_value_type.m_struct_type);
				break;
				case non_nullable_value_type.production_kind.g_non_nullable_value_type_2:
					// traverse syntax tree node associated with production
					// non-nullable-value-type: enum-type

						TraverseCommon (p_non_nullable_value_type.m_enum_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_non_nullable_value_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule non-nullable-value-type

		//
		// create syntax tree node associated with production
		// non-nullable-value-type: struct-type

		//

		public non_nullable_value_type non_nullable_value_type_1 (struct_type p_struct_type)
		{
			non_nullable_value_type p_non_nullable_value_type_ref = new non_nullable_value_type(p_struct_type);
			p_struct_type.parent = p_non_nullable_value_type_ref;
			Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_nullable_value_type.production_kind.g_non_nullable_value_type_1, p_non_nullable_value_type_ref);
			return p_non_nullable_value_type_ref;
		}

		//
		// create syntax tree node associated with production
		// non-nullable-value-type: enum-type

		//

		public non_nullable_value_type non_nullable_value_type_2 (enum_type p_enum_type)
		{
			non_nullable_value_type p_non_nullable_value_type_ref = new non_nullable_value_type(p_enum_type);
			p_enum_type.parent = p_non_nullable_value_type_ref;
			Raise_non_nullable_value_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_nullable_value_type.production_kind.g_non_nullable_value_type_2, p_non_nullable_value_type_ref);
			return p_non_nullable_value_type_ref;
		}
		#endregion
	};
}
