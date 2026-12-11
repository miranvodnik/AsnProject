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
	// class associated with syntax rule enum-body
	//

	[DataContract]
	public class	enum_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule enum-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule enum-body
		{
			g_enum_body_1 = 1,	// '{' enum-member-declarations-optional coma-sign-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule enum-body

		// markers associated with production: enum-body -> '{' enum-member-declarations-optional coma-sign-optional '}'

		public enum production_marker_1 : ushort
		{
			m_enum_member_declarations_optional,
			m_coma_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule enum-body

		// Constructor declaration(s) associated with production(s) of syntax rule enum-body

		//
		// Constructor associated with the following production(s)
		// enum-body -> '{' enum-member-declarations-optional coma-sign-optional '}'

		//

		public enum_body (SyntaxTreeToken p_token, enum_member_declarations_optional p_enum_member_declarations_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._enum_body_ID, (uint) production_kind.g_enum_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_lcb = p_token;
			children[1] = m_enum_member_declarations_optional = p_enum_member_declarations_optional;
			children[2] = m_coma_sign_optional = p_coma_sign_optional;
			children[3] = m_rcb = p_token_1;
		}

		public enum_body () { }

		// Copy constructor

		public enum_body (enum_body p_enum_body) : base (p_enum_body.id, p_enum_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_enum_body.appInfo;
			switch ((production_kind) p_enum_body.kind)
			{
				case production_kind.g_enum_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_lcb = (p_enum_body.m_lcb != null) ? new SyntaxTreeToken (p_enum_body.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_enum_member_declarations_optional = (p_enum_body.m_enum_member_declarations_optional != null) ? new enum_member_declarations_optional (p_enum_body.m_enum_member_declarations_optional) : null) != null) m_enum_member_declarations_optional.parent = this;
					if ((children [2] = m_coma_sign_optional = (p_enum_body.m_coma_sign_optional != null) ? new coma_sign_optional (p_enum_body.m_coma_sign_optional) : null) != null) m_coma_sign_optional.parent = this;
					if ((children [3] = m_rcb = (p_enum_body.m_rcb != null) ? new SyntaxTreeToken (p_enum_body.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "enum_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new enum_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_enum_member_declarations_optional?.Dispose ();
			m_coma_sign_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule enum-body

		// Content changing function(s) associated with production(s) of syntax rule enum-body

		//
		// Content changing function associated with following production(s)
		// enum-body -> '{' enum-member-declarations-optional coma-sign-optional '}'

		//

		public void change(SyntaxTreeToken p_token, enum_member_declarations_optional p_enum_member_declarations_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_lcb = p_token;
			children [1] = m_enum_member_declarations_optional = p_enum_member_declarations_optional;
			children [2] = m_coma_sign_optional = p_coma_sign_optional;
			children [3] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule enum-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_enum_member_declarations_optional != null) && m_enum_member_declarations_optional.checkInclusion (element) ||
				(m_coma_sign_optional != null) && m_coma_sign_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule enum-body

		//
		// emit production tree node associated with any production of syntax rule enum-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_enum_body_1:
					// emit syntax tree node associated with production
					// enum-body: '{' enum-member-declarations-optional coma-sign-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_enum_member_declarations_optional.Emit (depth - 1);
					s += " ";
					s += m_coma_sign_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule enum-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "enum_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_enum_body_1:
					// emit syntax tree node associated with production
					// enum-body: '{' enum-member-declarations-optional coma-sign-optional '}'

					s += "lcb";
					s += ' ';
					s += m_enum_member_declarations_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_coma_sign_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule enum-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule enum-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			enum_body.production_kind kind = (enum_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case enum_body.production_kind.g_enum_body_1:
					// traverse syntax tree node associated with production
					// enum-body: '{' enum-member-declarations-optional coma-sign-optional '}'

						m_lcb.Visit (visitor, appData);
						m_enum_member_declarations_optional.Visit (visitor, appData);
						m_coma_sign_optional.Visit (visitor, appData);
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
			m_enum_member_declarations_optional?.reparent (this);
			m_coma_sign_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule enum-body
		//

		public void _init ()
		{
			m_lcb = null;
			m_enum_member_declarations_optional = null;
			m_coma_sign_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule enum-body

		// counter of all nodes associated with syntax rule enum-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule enum-body
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_enum_member_declarations_optional")] public enum_member_declarations_optional m_enum_member_declarations_optional { get; private set; }
		[DataMember (Name = "m_coma_sign_optional")] public coma_sign_optional m_coma_sign_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule enum-body

		// delegate function (callback) prototype associated with syntax rule enum-body
		public delegate bool enum_body_Callback (SyntaxTreeCallbackReason reason, enum_body.production_kind kind, enum_body p_enum_body);

		// event associated with syntax rule enum-body
		public event enum_body_Callback enum_body_Event;

		// event trigger associated with syntax rule enum-body
		public bool Raise_enum_body_Event (SyntaxTreeCallbackReason reason, enum_body.production_kind kind, enum_body p_enum_body)
		{
			bool? status = enum_body_Event?.Invoke (reason, kind, p_enum_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule enum-body
		//
		// traverse syntax tree node associated with any production of syntax rule enum-body
		//

		public void Traverse (enum_body p_enum_body)
		{
			if (p_enum_body.isLocked())
				return;
			p_enum_body.dolock();
			enum_body.production_kind kind = (enum_body.production_kind) p_enum_body.kind;
			p_enum_body.turn_reset ();
			if (Raise_enum_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_enum_body))
			switch (kind)
			{
				case enum_body.production_kind.g_enum_body_1:
					// traverse syntax tree node associated with production
					// enum-body: '{' enum-member-declarations-optional coma-sign-optional '}'

					if (Raise_enum_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_body))
						Traverse (p_enum_body.m_enum_member_declarations_optional);
					p_enum_body.turn_inc ();
					if (Raise_enum_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_body))
						Traverse (p_enum_body.m_coma_sign_optional);
					p_enum_body.turn_inc ();
					Raise_enum_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_body);
				break;
			}
			Raise_enum_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_enum_body);
			p_enum_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule enum-body
		//

		public void TraverseCommon (enum_body p_enum_body)
		{
			enum_body.production_kind kind = (enum_body.production_kind) p_enum_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_enum_body))
			switch (kind)
			{
				case enum_body.production_kind.g_enum_body_1:
					// traverse syntax tree node associated with production
					// enum-body: '{' enum-member-declarations-optional coma-sign-optional '}'

						TraverseCommon (p_enum_body.m_lcb);
						TraverseCommon (p_enum_body.m_enum_member_declarations_optional);
						TraverseCommon (p_enum_body.m_coma_sign_optional);
						TraverseCommon (p_enum_body.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_enum_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule enum-body

		//
		// create syntax tree node associated with production
		// enum-body: '{' enum-member-declarations-optional coma-sign-optional '}'

		//

		public enum_body enum_body_1 (SyntaxTreeToken p_token, enum_member_declarations_optional p_enum_member_declarations_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			enum_body p_enum_body_ref = new enum_body(p_token, p_enum_member_declarations_optional, p_coma_sign_optional, p_token_1);
			p_token.parent = p_enum_body_ref;
			p_enum_member_declarations_optional.parent = p_enum_body_ref;
			p_coma_sign_optional.parent = p_enum_body_ref;
			p_token_1.parent = p_enum_body_ref;
			Raise_enum_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_body.production_kind.g_enum_body_1, p_enum_body_ref);
			return p_enum_body_ref;
		}
		#endregion
	};
}
