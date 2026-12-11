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
	// class associated with syntax rule struct-type
	//

	[DataContract]
	public class	struct_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-type
		{
			g_struct_type_1 = 1,	// type-name

			g_struct_type_2 = 2,	// simple-type

			g_struct_type_3 = 3,	// tuple-type

		};
		#endregion
		#region production markers associated with the syntax rule struct-type

		// markers associated with production: struct-type -> type-name

		public enum production_marker_1 : ushort
		{
			m_type_name,
			final
		};

		// markers associated with production: struct-type -> simple-type

		public enum production_marker_2 : ushort
		{
			m_simple_type,
			final
		};

		// markers associated with production: struct-type -> tuple-type

		public enum production_marker_3 : ushort
		{
			m_tuple_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-type

		// Constructor declaration(s) associated with production(s) of syntax rule struct-type

		//
		// Constructor associated with the following production(s)
		// struct-type -> type-name

		//

		public struct_type (type_name p_type_name) : base ((uint) ProductionID._struct_type_ID, (uint) production_kind.g_struct_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_name = p_type_name;
		}

		//
		// Constructor associated with the following production(s)
		// struct-type -> simple-type

		//

		public struct_type (simple_type p_simple_type) : base ((uint) ProductionID._struct_type_ID, (uint) production_kind.g_struct_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_simple_type = p_simple_type;
		}

		//
		// Constructor associated with the following production(s)
		// struct-type -> tuple-type

		//

		public struct_type (tuple_type p_tuple_type) : base ((uint) ProductionID._struct_type_ID, (uint) production_kind.g_struct_type_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_tuple_type = p_tuple_type;
		}

		public struct_type () { }

		// Copy constructor

		public struct_type (struct_type p_struct_type) : base (p_struct_type.id, p_struct_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_type.appInfo;
			switch ((production_kind) p_struct_type.kind)
			{
				case production_kind.g_struct_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_name = (p_struct_type.m_type_name != null) ? new type_name (p_struct_type.m_type_name) : null) != null) m_type_name.parent = this;
					break;
				case production_kind.g_struct_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_simple_type = (p_struct_type.m_simple_type != null) ? new simple_type (p_struct_type.m_simple_type) : null) != null) m_simple_type.parent = this;
					break;
				case production_kind.g_struct_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_tuple_type = (p_struct_type.m_tuple_type != null) ? new tuple_type (p_struct_type.m_tuple_type) : null) != null) m_tuple_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type_name?.Dispose ();
			m_simple_type?.Dispose ();
			m_tuple_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-type

		// Content changing function(s) associated with production(s) of syntax rule struct-type

		//
		// Content changing function associated with following production(s)
		// struct-type -> type-name

		//

		public void change(type_name p_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_name = p_type_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-type -> simple-type

		//

		public void change(simple_type p_simple_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_simple_type = p_simple_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-type -> tuple-type

		//

		public void change(tuple_type p_tuple_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_type_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_tuple_type = p_tuple_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type_name != null) && m_type_name.checkInclusion (element) ||
				(m_simple_type != null) && m_simple_type.checkInclusion (element) ||
				(m_tuple_type != null) && m_tuple_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-type

		//
		// emit production tree node associated with any production of syntax rule struct-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_type_1:
					// emit syntax tree node associated with production
					// struct-type: type-name

					s += m_type_name.Emit (depth - 1);
				break;
				case production_kind.g_struct_type_2:
					// emit syntax tree node associated with production
					// struct-type: simple-type

					s += m_simple_type.Emit (depth - 1);
				break;
				case production_kind.g_struct_type_3:
					// emit syntax tree node associated with production
					// struct-type: tuple-type

					s += m_tuple_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_type_1:
					// emit syntax tree node associated with production
					// struct-type: type-name

					s += m_type_name.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_type_2:
					// emit syntax tree node associated with production
					// struct-type: simple-type

					s += m_simple_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_type_3:
					// emit syntax tree node associated with production
					// struct-type: tuple-type

					s += m_tuple_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_type.production_kind kind = (struct_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_type.production_kind.g_struct_type_1:
					// traverse syntax tree node associated with production
					// struct-type: type-name

						m_type_name.Visit (visitor, appData);
				break;
				case struct_type.production_kind.g_struct_type_2:
					// traverse syntax tree node associated with production
					// struct-type: simple-type

						m_simple_type.Visit (visitor, appData);
				break;
				case struct_type.production_kind.g_struct_type_3:
					// traverse syntax tree node associated with production
					// struct-type: tuple-type

						m_tuple_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type_name?.reparent (this);
			m_simple_type?.reparent (this);
			m_tuple_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-type
		//

		public void _init ()
		{
			m_type_name = null;
			m_simple_type = null;
			m_tuple_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-type

		// counter of all nodes associated with syntax rule struct-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-type
		[DataMember (Name = "m_type_name")] public type_name m_type_name { get; private set; }
		[DataMember (Name = "m_simple_type")] public simple_type m_simple_type { get; private set; }
		[DataMember (Name = "m_tuple_type")] public tuple_type m_tuple_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-type

		// delegate function (callback) prototype associated with syntax rule struct-type
		public delegate bool struct_type_Callback (SyntaxTreeCallbackReason reason, struct_type.production_kind kind, struct_type p_struct_type);

		// event associated with syntax rule struct-type
		public event struct_type_Callback struct_type_Event;

		// event trigger associated with syntax rule struct-type
		public bool Raise_struct_type_Event (SyntaxTreeCallbackReason reason, struct_type.production_kind kind, struct_type p_struct_type)
		{
			bool? status = struct_type_Event?.Invoke (reason, kind, p_struct_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-type
		//
		// traverse syntax tree node associated with any production of syntax rule struct-type
		//

		public void Traverse (struct_type p_struct_type)
		{
			if (p_struct_type.isLocked())
				return;
			p_struct_type.dolock();
			struct_type.production_kind kind = (struct_type.production_kind) p_struct_type.kind;
			p_struct_type.turn_reset ();
			if (Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_type))
			switch (kind)
			{
				case struct_type.production_kind.g_struct_type_1:
					// traverse syntax tree node associated with production
					// struct-type: type-name

					if (Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_type))
						Traverse (p_struct_type.m_type_name);
					p_struct_type.turn_inc ();
					Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_type);
				break;
				case struct_type.production_kind.g_struct_type_2:
					// traverse syntax tree node associated with production
					// struct-type: simple-type

					if (Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_type))
						Traverse (p_struct_type.m_simple_type);
					p_struct_type.turn_inc ();
					Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_type);
				break;
				case struct_type.production_kind.g_struct_type_3:
					// traverse syntax tree node associated with production
					// struct-type: tuple-type

					if (Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_type))
						Traverse (p_struct_type.m_tuple_type);
					p_struct_type.turn_inc ();
					Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_type);
				break;
			}
			Raise_struct_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_type);
			p_struct_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-type
		//

		public void TraverseCommon (struct_type p_struct_type)
		{
			struct_type.production_kind kind = (struct_type.production_kind) p_struct_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_type))
			switch (kind)
			{
				case struct_type.production_kind.g_struct_type_1:
					// traverse syntax tree node associated with production
					// struct-type: type-name

						TraverseCommon (p_struct_type.m_type_name);
				break;
				case struct_type.production_kind.g_struct_type_2:
					// traverse syntax tree node associated with production
					// struct-type: simple-type

						TraverseCommon (p_struct_type.m_simple_type);
				break;
				case struct_type.production_kind.g_struct_type_3:
					// traverse syntax tree node associated with production
					// struct-type: tuple-type

						TraverseCommon (p_struct_type.m_tuple_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-type

		//
		// create syntax tree node associated with production
		// struct-type: type-name

		//

		public struct_type struct_type_1 (type_name p_type_name)
		{
			struct_type p_struct_type_ref = new struct_type(p_type_name);
			p_type_name.parent = p_struct_type_ref;
			Raise_struct_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_type.production_kind.g_struct_type_1, p_struct_type_ref);
			return p_struct_type_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-type: simple-type

		//

		public struct_type struct_type_2 (simple_type p_simple_type)
		{
			struct_type p_struct_type_ref = new struct_type(p_simple_type);
			p_simple_type.parent = p_struct_type_ref;
			Raise_struct_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_type.production_kind.g_struct_type_2, p_struct_type_ref);
			return p_struct_type_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-type: tuple-type

		//

		public struct_type struct_type_3 (tuple_type p_tuple_type)
		{
			struct_type p_struct_type_ref = new struct_type(p_tuple_type);
			p_tuple_type.parent = p_struct_type_ref;
			Raise_struct_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_type.production_kind.g_struct_type_3, p_struct_type_ref);
			return p_struct_type_ref;
		}
		#endregion
	};
}
