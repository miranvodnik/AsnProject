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
	// class associated with syntax rule struct-body
	//

	[DataContract]
	public class	struct_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-body
		{
			g_struct_body_1 = 1,	// '{' struct-member-declarations-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule struct-body

		// markers associated with production: struct-body -> '{' struct-member-declarations-optional '}'

		public enum production_marker_1 : ushort
		{
			m_struct_member_declarations_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-body

		// Constructor declaration(s) associated with production(s) of syntax rule struct-body

		//
		// Constructor associated with the following production(s)
		// struct-body -> '{' struct-member-declarations-optional '}'

		//

		public struct_body (SyntaxTreeToken p_token, struct_member_declarations_optional p_struct_member_declarations_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._struct_body_ID, (uint) production_kind.g_struct_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lcb = p_token;
			children[1] = m_struct_member_declarations_optional = p_struct_member_declarations_optional;
			children[2] = m_rcb = p_token_1;
		}

		public struct_body () { }

		// Copy constructor

		public struct_body (struct_body p_struct_body) : base (p_struct_body.id, p_struct_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_body.appInfo;
			switch ((production_kind) p_struct_body.kind)
			{
				case production_kind.g_struct_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lcb = (p_struct_body.m_lcb != null) ? new SyntaxTreeToken (p_struct_body.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_struct_member_declarations_optional = (p_struct_body.m_struct_member_declarations_optional != null) ? new struct_member_declarations_optional (p_struct_body.m_struct_member_declarations_optional) : null) != null) m_struct_member_declarations_optional.parent = this;
					if ((children [2] = m_rcb = (p_struct_body.m_rcb != null) ? new SyntaxTreeToken (p_struct_body.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_struct_member_declarations_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-body

		// Content changing function(s) associated with production(s) of syntax rule struct-body

		//
		// Content changing function associated with following production(s)
		// struct-body -> '{' struct-member-declarations-optional '}'

		//

		public void change(SyntaxTreeToken p_token, struct_member_declarations_optional p_struct_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lcb = p_token;
			children [1] = m_struct_member_declarations_optional = p_struct_member_declarations_optional;
			children [2] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_struct_member_declarations_optional != null) && m_struct_member_declarations_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-body

		//
		// emit production tree node associated with any production of syntax rule struct-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_body_1:
					// emit syntax tree node associated with production
					// struct-body: '{' struct-member-declarations-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_struct_member_declarations_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_body_1:
					// emit syntax tree node associated with production
					// struct-body: '{' struct-member-declarations-optional '}'

					s += "lcb";
					s += ' ';
					s += m_struct_member_declarations_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_body.production_kind kind = (struct_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_body.production_kind.g_struct_body_1:
					// traverse syntax tree node associated with production
					// struct-body: '{' struct-member-declarations-optional '}'

						m_lcb.Visit (visitor, appData);
						m_struct_member_declarations_optional.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lcb?.reparent (this);
			m_struct_member_declarations_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-body
		//

		public void _init ()
		{
			m_lcb = null;
			m_struct_member_declarations_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-body

		// counter of all nodes associated with syntax rule struct-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-body
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_struct_member_declarations_optional")] public struct_member_declarations_optional m_struct_member_declarations_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-body

		// delegate function (callback) prototype associated with syntax rule struct-body
		public delegate bool struct_body_Callback (SyntaxTreeCallbackReason reason, struct_body.production_kind kind, struct_body p_struct_body);

		// event associated with syntax rule struct-body
		public event struct_body_Callback struct_body_Event;

		// event trigger associated with syntax rule struct-body
		public bool Raise_struct_body_Event (SyntaxTreeCallbackReason reason, struct_body.production_kind kind, struct_body p_struct_body)
		{
			bool? status = struct_body_Event?.Invoke (reason, kind, p_struct_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-body
		//
		// traverse syntax tree node associated with any production of syntax rule struct-body
		//

		public void Traverse (struct_body p_struct_body)
		{
			if (p_struct_body.isLocked())
				return;
			p_struct_body.dolock();
			struct_body.production_kind kind = (struct_body.production_kind) p_struct_body.kind;
			p_struct_body.turn_reset ();
			if (Raise_struct_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_body))
			switch (kind)
			{
				case struct_body.production_kind.g_struct_body_1:
					// traverse syntax tree node associated with production
					// struct-body: '{' struct-member-declarations-optional '}'

					if (Raise_struct_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_body))
						Traverse (p_struct_body.m_struct_member_declarations_optional);
					p_struct_body.turn_inc ();
					Raise_struct_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_body);
				break;
			}
			Raise_struct_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_body);
			p_struct_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-body
		//

		public void TraverseCommon (struct_body p_struct_body)
		{
			struct_body.production_kind kind = (struct_body.production_kind) p_struct_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_body))
			switch (kind)
			{
				case struct_body.production_kind.g_struct_body_1:
					// traverse syntax tree node associated with production
					// struct-body: '{' struct-member-declarations-optional '}'

						TraverseCommon (p_struct_body.m_lcb);
						TraverseCommon (p_struct_body.m_struct_member_declarations_optional);
						TraverseCommon (p_struct_body.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-body

		//
		// create syntax tree node associated with production
		// struct-body: '{' struct-member-declarations-optional '}'

		//

		public struct_body struct_body_1 (SyntaxTreeToken p_token, struct_member_declarations_optional p_struct_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			struct_body p_struct_body_ref = new struct_body(p_token, p_struct_member_declarations_optional, p_token_1);
			p_token.parent = p_struct_body_ref;
			p_struct_member_declarations_optional.parent = p_struct_body_ref;
			p_token_1.parent = p_struct_body_ref;
			Raise_struct_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_body.production_kind.g_struct_body_1, p_struct_body_ref);
			return p_struct_body_ref;
		}
		#endregion
	};
}
