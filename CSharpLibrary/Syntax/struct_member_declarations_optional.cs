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
	// class associated with syntax rule struct-member-declarations-optional
	//

	[DataContract]
	public class	struct_member_declarations_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-member-declarations-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-member-declarations-optional
		{
			g_struct_member_declarations_optional_1 = 1,	// %empty

			g_struct_member_declarations_optional_2 = 2,	// struct-member-declarations

		};
		#endregion
		#region production markers associated with the syntax rule struct-member-declarations-optional

		// markers associated with production: struct-member-declarations-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: struct-member-declarations-optional -> struct-member-declarations

		public enum production_marker_2 : ushort
		{
			m_struct_member_declarations,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-member-declarations-optional

		// Constructor declaration(s) associated with production(s) of syntax rule struct-member-declarations-optional

		//
		// Constructor associated with the following production(s)
		// struct-member-declarations-optional -> %empty

		//

		public struct_member_declarations_optional () : base ((uint) ProductionID._struct_member_declarations_optional_ID, (uint) production_kind.g_struct_member_declarations_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declarations-optional -> struct-member-declarations

		//

		public struct_member_declarations_optional (struct_member_declarations p_struct_member_declarations) : base ((uint) ProductionID._struct_member_declarations_optional_ID, (uint) production_kind.g_struct_member_declarations_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_struct_member_declarations = p_struct_member_declarations;
		}

		// Copy constructor

		public struct_member_declarations_optional (struct_member_declarations_optional p_struct_member_declarations_optional) : base (p_struct_member_declarations_optional.id, p_struct_member_declarations_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_member_declarations_optional.appInfo;
			switch ((production_kind) p_struct_member_declarations_optional.kind)
			{
				case production_kind.g_struct_member_declarations_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_struct_member_declarations_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_struct_member_declarations = (p_struct_member_declarations_optional.m_struct_member_declarations != null) ? new struct_member_declarations (p_struct_member_declarations_optional.m_struct_member_declarations) : null) != null) m_struct_member_declarations.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_member_declarations_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_member_declarations_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_struct_member_declarations?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-member-declarations-optional

		// Content changing function(s) associated with production(s) of syntax rule struct-member-declarations-optional

		//
		// Content changing function associated with following production(s)
		// struct-member-declarations-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declarations_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declarations-optional -> struct-member-declarations

		//

		public void change(struct_member_declarations p_struct_member_declarations)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declarations_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_struct_member_declarations = p_struct_member_declarations;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-member-declarations-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_struct_member_declarations != null) && m_struct_member_declarations.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-member-declarations-optional

		//
		// emit production tree node associated with any production of syntax rule struct-member-declarations-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_member_declarations_optional_1:
					// emit syntax tree node associated with production
					// struct-member-declarations-optional: %empty

				break;
				case production_kind.g_struct_member_declarations_optional_2:
					// emit syntax tree node associated with production
					// struct-member-declarations-optional: struct-member-declarations

					s += m_struct_member_declarations.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-member-declarations-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_member_declarations_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_member_declarations_optional_1:
					// emit syntax tree node associated with production
					// struct-member-declarations-optional: %empty

				break;
				case production_kind.g_struct_member_declarations_optional_2:
					// emit syntax tree node associated with production
					// struct-member-declarations-optional: struct-member-declarations

					s += m_struct_member_declarations.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-member-declarations-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-member-declarations-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_member_declarations_optional.production_kind kind = (struct_member_declarations_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_1:
					// traverse syntax tree node associated with production
					// struct-member-declarations-optional: %empty

				break;
				case struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_2:
					// traverse syntax tree node associated with production
					// struct-member-declarations-optional: struct-member-declarations

						m_struct_member_declarations.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_struct_member_declarations?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-member-declarations-optional
		//

		public void _init ()
		{
			m_struct_member_declarations = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-member-declarations-optional

		// counter of all nodes associated with syntax rule struct-member-declarations-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-member-declarations-optional
		[DataMember (Name = "m_struct_member_declarations")] public struct_member_declarations m_struct_member_declarations { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-member-declarations-optional

		// delegate function (callback) prototype associated with syntax rule struct-member-declarations-optional
		public delegate bool struct_member_declarations_optional_Callback (SyntaxTreeCallbackReason reason, struct_member_declarations_optional.production_kind kind, struct_member_declarations_optional p_struct_member_declarations_optional);

		// event associated with syntax rule struct-member-declarations-optional
		public event struct_member_declarations_optional_Callback struct_member_declarations_optional_Event;

		// event trigger associated with syntax rule struct-member-declarations-optional
		public bool Raise_struct_member_declarations_optional_Event (SyntaxTreeCallbackReason reason, struct_member_declarations_optional.production_kind kind, struct_member_declarations_optional p_struct_member_declarations_optional)
		{
			bool? status = struct_member_declarations_optional_Event?.Invoke (reason, kind, p_struct_member_declarations_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-member-declarations-optional
		//
		// traverse syntax tree node associated with any production of syntax rule struct-member-declarations-optional
		//

		public void Traverse (struct_member_declarations_optional p_struct_member_declarations_optional)
		{
			if (p_struct_member_declarations_optional.isLocked())
				return;
			p_struct_member_declarations_optional.dolock();
			struct_member_declarations_optional.production_kind kind = (struct_member_declarations_optional.production_kind) p_struct_member_declarations_optional.kind;
			p_struct_member_declarations_optional.turn_reset ();
			if (Raise_struct_member_declarations_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_member_declarations_optional))
			switch (kind)
			{
				case struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_1:
					// traverse syntax tree node associated with production
					// struct-member-declarations-optional: %empty

				break;
				case struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_2:
					// traverse syntax tree node associated with production
					// struct-member-declarations-optional: struct-member-declarations

					if (Raise_struct_member_declarations_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declarations_optional))
						Traverse (p_struct_member_declarations_optional.m_struct_member_declarations);
					p_struct_member_declarations_optional.turn_inc ();
					Raise_struct_member_declarations_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declarations_optional);
				break;
			}
			Raise_struct_member_declarations_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_member_declarations_optional);
			p_struct_member_declarations_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-member-declarations-optional
		//

		public void TraverseCommon (struct_member_declarations_optional p_struct_member_declarations_optional)
		{
			struct_member_declarations_optional.production_kind kind = (struct_member_declarations_optional.production_kind) p_struct_member_declarations_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_member_declarations_optional))
			switch (kind)
			{
				case struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_1:
					// traverse syntax tree node associated with production
					// struct-member-declarations-optional: %empty

				break;
				case struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_2:
					// traverse syntax tree node associated with production
					// struct-member-declarations-optional: struct-member-declarations

						TraverseCommon (p_struct_member_declarations_optional.m_struct_member_declarations);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_member_declarations_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-member-declarations-optional

		//
		// create syntax tree node associated with production
		// struct-member-declarations-optional: %empty

		//

		public struct_member_declarations_optional struct_member_declarations_optional_1 ()
		{
			struct_member_declarations_optional p_struct_member_declarations_optional_ref = new struct_member_declarations_optional();
			Raise_struct_member_declarations_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_1, p_struct_member_declarations_optional_ref);
			return p_struct_member_declarations_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declarations-optional: struct-member-declarations

		//

		public struct_member_declarations_optional struct_member_declarations_optional_2 (struct_member_declarations p_struct_member_declarations)
		{
			struct_member_declarations_optional p_struct_member_declarations_optional_ref = new struct_member_declarations_optional(p_struct_member_declarations);
			p_struct_member_declarations.parent = p_struct_member_declarations_optional_ref;
			Raise_struct_member_declarations_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declarations_optional.production_kind.g_struct_member_declarations_optional_2, p_struct_member_declarations_optional_ref);
			return p_struct_member_declarations_optional_ref;
		}
		#endregion
	};
}
