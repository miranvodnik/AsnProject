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
	// class associated with syntax rule struct-interfaces-optional
	//

	[DataContract]
	public class	struct_interfaces_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-interfaces-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-interfaces-optional
		{
			g_struct_interfaces_optional_1 = 1,	// %empty

			g_struct_interfaces_optional_2 = 2,	// struct-interfaces

		};
		#endregion
		#region production markers associated with the syntax rule struct-interfaces-optional

		// markers associated with production: struct-interfaces-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: struct-interfaces-optional -> struct-interfaces

		public enum production_marker_2 : ushort
		{
			m_struct_interfaces,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-interfaces-optional

		// Constructor declaration(s) associated with production(s) of syntax rule struct-interfaces-optional

		//
		// Constructor associated with the following production(s)
		// struct-interfaces-optional -> %empty

		//

		public struct_interfaces_optional () : base ((uint) ProductionID._struct_interfaces_optional_ID, (uint) production_kind.g_struct_interfaces_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// struct-interfaces-optional -> struct-interfaces

		//

		public struct_interfaces_optional (struct_interfaces p_struct_interfaces) : base ((uint) ProductionID._struct_interfaces_optional_ID, (uint) production_kind.g_struct_interfaces_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_struct_interfaces = p_struct_interfaces;
		}

		// Copy constructor

		public struct_interfaces_optional (struct_interfaces_optional p_struct_interfaces_optional) : base (p_struct_interfaces_optional.id, p_struct_interfaces_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_interfaces_optional.appInfo;
			switch ((production_kind) p_struct_interfaces_optional.kind)
			{
				case production_kind.g_struct_interfaces_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_struct_interfaces_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_struct_interfaces = (p_struct_interfaces_optional.m_struct_interfaces != null) ? new struct_interfaces (p_struct_interfaces_optional.m_struct_interfaces) : null) != null) m_struct_interfaces.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_interfaces_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_interfaces_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_struct_interfaces?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-interfaces-optional

		// Content changing function(s) associated with production(s) of syntax rule struct-interfaces-optional

		//
		// Content changing function associated with following production(s)
		// struct-interfaces-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_interfaces_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-interfaces-optional -> struct-interfaces

		//

		public void change(struct_interfaces p_struct_interfaces)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_interfaces_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_struct_interfaces = p_struct_interfaces;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-interfaces-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_struct_interfaces != null) && m_struct_interfaces.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-interfaces-optional

		//
		// emit production tree node associated with any production of syntax rule struct-interfaces-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_interfaces_optional_1:
					// emit syntax tree node associated with production
					// struct-interfaces-optional: %empty

				break;
				case production_kind.g_struct_interfaces_optional_2:
					// emit syntax tree node associated with production
					// struct-interfaces-optional: struct-interfaces

					s += m_struct_interfaces.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-interfaces-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_interfaces_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_interfaces_optional_1:
					// emit syntax tree node associated with production
					// struct-interfaces-optional: %empty

				break;
				case production_kind.g_struct_interfaces_optional_2:
					// emit syntax tree node associated with production
					// struct-interfaces-optional: struct-interfaces

					s += m_struct_interfaces.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-interfaces-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-interfaces-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_interfaces_optional.production_kind kind = (struct_interfaces_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_interfaces_optional.production_kind.g_struct_interfaces_optional_1:
					// traverse syntax tree node associated with production
					// struct-interfaces-optional: %empty

				break;
				case struct_interfaces_optional.production_kind.g_struct_interfaces_optional_2:
					// traverse syntax tree node associated with production
					// struct-interfaces-optional: struct-interfaces

						m_struct_interfaces.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_struct_interfaces?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-interfaces-optional
		//

		public void _init ()
		{
			m_struct_interfaces = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-interfaces-optional

		// counter of all nodes associated with syntax rule struct-interfaces-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-interfaces-optional
		[DataMember (Name = "m_struct_interfaces")] public struct_interfaces m_struct_interfaces { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-interfaces-optional

		// delegate function (callback) prototype associated with syntax rule struct-interfaces-optional
		public delegate bool struct_interfaces_optional_Callback (SyntaxTreeCallbackReason reason, struct_interfaces_optional.production_kind kind, struct_interfaces_optional p_struct_interfaces_optional);

		// event associated with syntax rule struct-interfaces-optional
		public event struct_interfaces_optional_Callback struct_interfaces_optional_Event;

		// event trigger associated with syntax rule struct-interfaces-optional
		public bool Raise_struct_interfaces_optional_Event (SyntaxTreeCallbackReason reason, struct_interfaces_optional.production_kind kind, struct_interfaces_optional p_struct_interfaces_optional)
		{
			bool? status = struct_interfaces_optional_Event?.Invoke (reason, kind, p_struct_interfaces_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-interfaces-optional
		//
		// traverse syntax tree node associated with any production of syntax rule struct-interfaces-optional
		//

		public void Traverse (struct_interfaces_optional p_struct_interfaces_optional)
		{
			if (p_struct_interfaces_optional.isLocked())
				return;
			p_struct_interfaces_optional.dolock();
			struct_interfaces_optional.production_kind kind = (struct_interfaces_optional.production_kind) p_struct_interfaces_optional.kind;
			p_struct_interfaces_optional.turn_reset ();
			if (Raise_struct_interfaces_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_interfaces_optional))
			switch (kind)
			{
				case struct_interfaces_optional.production_kind.g_struct_interfaces_optional_1:
					// traverse syntax tree node associated with production
					// struct-interfaces-optional: %empty

				break;
				case struct_interfaces_optional.production_kind.g_struct_interfaces_optional_2:
					// traverse syntax tree node associated with production
					// struct-interfaces-optional: struct-interfaces

					if (Raise_struct_interfaces_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_interfaces_optional))
						Traverse (p_struct_interfaces_optional.m_struct_interfaces);
					p_struct_interfaces_optional.turn_inc ();
					Raise_struct_interfaces_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_interfaces_optional);
				break;
			}
			Raise_struct_interfaces_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_interfaces_optional);
			p_struct_interfaces_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-interfaces-optional
		//

		public void TraverseCommon (struct_interfaces_optional p_struct_interfaces_optional)
		{
			struct_interfaces_optional.production_kind kind = (struct_interfaces_optional.production_kind) p_struct_interfaces_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_interfaces_optional))
			switch (kind)
			{
				case struct_interfaces_optional.production_kind.g_struct_interfaces_optional_1:
					// traverse syntax tree node associated with production
					// struct-interfaces-optional: %empty

				break;
				case struct_interfaces_optional.production_kind.g_struct_interfaces_optional_2:
					// traverse syntax tree node associated with production
					// struct-interfaces-optional: struct-interfaces

						TraverseCommon (p_struct_interfaces_optional.m_struct_interfaces);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_interfaces_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-interfaces-optional

		//
		// create syntax tree node associated with production
		// struct-interfaces-optional: %empty

		//

		public struct_interfaces_optional struct_interfaces_optional_1 ()
		{
			struct_interfaces_optional p_struct_interfaces_optional_ref = new struct_interfaces_optional();
			Raise_struct_interfaces_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_interfaces_optional.production_kind.g_struct_interfaces_optional_1, p_struct_interfaces_optional_ref);
			return p_struct_interfaces_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-interfaces-optional: struct-interfaces

		//

		public struct_interfaces_optional struct_interfaces_optional_2 (struct_interfaces p_struct_interfaces)
		{
			struct_interfaces_optional p_struct_interfaces_optional_ref = new struct_interfaces_optional(p_struct_interfaces);
			p_struct_interfaces.parent = p_struct_interfaces_optional_ref;
			Raise_struct_interfaces_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_interfaces_optional.production_kind.g_struct_interfaces_optional_2, p_struct_interfaces_optional_ref);
			return p_struct_interfaces_optional_ref;
		}
		#endregion
	};
}
