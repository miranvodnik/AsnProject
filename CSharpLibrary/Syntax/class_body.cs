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
	// class associated with syntax rule class-body
	//

	[DataContract]
	public class	class_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule class-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule class-body
		{
			g_class_body_1 = 1,	// '{' class-member-declarations-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule class-body

		// markers associated with production: class-body -> '{' class-member-declarations-optional '}'

		public enum production_marker_1 : ushort
		{
			m_class_member_declarations_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule class-body

		// Constructor declaration(s) associated with production(s) of syntax rule class-body

		//
		// Constructor associated with the following production(s)
		// class-body -> '{' class-member-declarations-optional '}'

		//

		public class_body (SyntaxTreeToken p_token, class_member_declarations_optional p_class_member_declarations_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._class_body_ID, (uint) production_kind.g_class_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lcb = p_token;
			children[1] = m_class_member_declarations_optional = p_class_member_declarations_optional;
			children[2] = m_rcb = p_token_1;
		}

		public class_body () { }

		// Copy constructor

		public class_body (class_body p_class_body) : base (p_class_body.id, p_class_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_class_body.appInfo;
			switch ((production_kind) p_class_body.kind)
			{
				case production_kind.g_class_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lcb = (p_class_body.m_lcb != null) ? new SyntaxTreeToken (p_class_body.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_class_member_declarations_optional = (p_class_body.m_class_member_declarations_optional != null) ? new class_member_declarations_optional (p_class_body.m_class_member_declarations_optional) : null) != null) m_class_member_declarations_optional.parent = this;
					if ((children [2] = m_rcb = (p_class_body.m_rcb != null) ? new SyntaxTreeToken (p_class_body.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "class_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new class_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_class_member_declarations_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule class-body

		// Content changing function(s) associated with production(s) of syntax rule class-body

		//
		// Content changing function associated with following production(s)
		// class-body -> '{' class-member-declarations-optional '}'

		//

		public void change(SyntaxTreeToken p_token, class_member_declarations_optional p_class_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lcb = p_token;
			children [1] = m_class_member_declarations_optional = p_class_member_declarations_optional;
			children [2] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule class-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_class_member_declarations_optional != null) && m_class_member_declarations_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule class-body

		//
		// emit production tree node associated with any production of syntax rule class-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_class_body_1:
					// emit syntax tree node associated with production
					// class-body: '{' class-member-declarations-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_class_member_declarations_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule class-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "class_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_class_body_1:
					// emit syntax tree node associated with production
					// class-body: '{' class-member-declarations-optional '}'

					s += "lcb";
					s += ' ';
					s += m_class_member_declarations_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule class-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule class-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			class_body.production_kind kind = (class_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case class_body.production_kind.g_class_body_1:
					// traverse syntax tree node associated with production
					// class-body: '{' class-member-declarations-optional '}'

						m_lcb.Visit (visitor, appData);
						m_class_member_declarations_optional.Visit (visitor, appData);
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
			m_class_member_declarations_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule class-body
		//

		public void _init ()
		{
			m_lcb = null;
			m_class_member_declarations_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule class-body

		// counter of all nodes associated with syntax rule class-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule class-body
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_class_member_declarations_optional")] public class_member_declarations_optional m_class_member_declarations_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule class-body

		// delegate function (callback) prototype associated with syntax rule class-body
		public delegate bool class_body_Callback (SyntaxTreeCallbackReason reason, class_body.production_kind kind, class_body p_class_body);

		// event associated with syntax rule class-body
		public event class_body_Callback class_body_Event;

		// event trigger associated with syntax rule class-body
		public bool Raise_class_body_Event (SyntaxTreeCallbackReason reason, class_body.production_kind kind, class_body p_class_body)
		{
			bool? status = class_body_Event?.Invoke (reason, kind, p_class_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule class-body
		//
		// traverse syntax tree node associated with any production of syntax rule class-body
		//

		public void Traverse (class_body p_class_body)
		{
			if (p_class_body.isLocked())
				return;
			p_class_body.dolock();
			class_body.production_kind kind = (class_body.production_kind) p_class_body.kind;
			p_class_body.turn_reset ();
			if (Raise_class_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_class_body))
			switch (kind)
			{
				case class_body.production_kind.g_class_body_1:
					// traverse syntax tree node associated with production
					// class-body: '{' class-member-declarations-optional '}'

					if (Raise_class_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_body))
						Traverse (p_class_body.m_class_member_declarations_optional);
					p_class_body.turn_inc ();
					Raise_class_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_body);
				break;
			}
			Raise_class_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_class_body);
			p_class_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule class-body
		//

		public void TraverseCommon (class_body p_class_body)
		{
			class_body.production_kind kind = (class_body.production_kind) p_class_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_class_body))
			switch (kind)
			{
				case class_body.production_kind.g_class_body_1:
					// traverse syntax tree node associated with production
					// class-body: '{' class-member-declarations-optional '}'

						TraverseCommon (p_class_body.m_lcb);
						TraverseCommon (p_class_body.m_class_member_declarations_optional);
						TraverseCommon (p_class_body.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_class_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule class-body

		//
		// create syntax tree node associated with production
		// class-body: '{' class-member-declarations-optional '}'

		//

		public class_body class_body_1 (SyntaxTreeToken p_token, class_member_declarations_optional p_class_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			class_body p_class_body_ref = new class_body(p_token, p_class_member_declarations_optional, p_token_1);
			p_token.parent = p_class_body_ref;
			p_class_member_declarations_optional.parent = p_class_body_ref;
			p_token_1.parent = p_class_body_ref;
			Raise_class_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_body.production_kind.g_class_body_1, p_class_body_ref);
			return p_class_body_ref;
		}
		#endregion
	};
}
