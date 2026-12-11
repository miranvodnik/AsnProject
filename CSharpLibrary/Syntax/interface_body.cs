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
	// class associated with syntax rule interface-body
	//

	[DataContract]
	public class	interface_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-body
		{
			g_interface_body_1 = 1,	// '{' interface-member-declarations-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule interface-body

		// markers associated with production: interface-body -> '{' interface-member-declarations-optional '}'

		public enum production_marker_1 : ushort
		{
			m_interface_member_declarations_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-body

		// Constructor declaration(s) associated with production(s) of syntax rule interface-body

		//
		// Constructor associated with the following production(s)
		// interface-body -> '{' interface-member-declarations-optional '}'

		//

		public interface_body (SyntaxTreeToken p_token, interface_member_declarations_optional p_interface_member_declarations_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._interface_body_ID, (uint) production_kind.g_interface_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lcb = p_token;
			children[1] = m_interface_member_declarations_optional = p_interface_member_declarations_optional;
			children[2] = m_rcb = p_token_1;
		}

		public interface_body () { }

		// Copy constructor

		public interface_body (interface_body p_interface_body) : base (p_interface_body.id, p_interface_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_body.appInfo;
			switch ((production_kind) p_interface_body.kind)
			{
				case production_kind.g_interface_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lcb = (p_interface_body.m_lcb != null) ? new SyntaxTreeToken (p_interface_body.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_interface_member_declarations_optional = (p_interface_body.m_interface_member_declarations_optional != null) ? new interface_member_declarations_optional (p_interface_body.m_interface_member_declarations_optional) : null) != null) m_interface_member_declarations_optional.parent = this;
					if ((children [2] = m_rcb = (p_interface_body.m_rcb != null) ? new SyntaxTreeToken (p_interface_body.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_interface_member_declarations_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-body

		// Content changing function(s) associated with production(s) of syntax rule interface-body

		//
		// Content changing function associated with following production(s)
		// interface-body -> '{' interface-member-declarations-optional '}'

		//

		public void change(SyntaxTreeToken p_token, interface_member_declarations_optional p_interface_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lcb = p_token;
			children [1] = m_interface_member_declarations_optional = p_interface_member_declarations_optional;
			children [2] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_interface_member_declarations_optional != null) && m_interface_member_declarations_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-body

		//
		// emit production tree node associated with any production of syntax rule interface-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_body_1:
					// emit syntax tree node associated with production
					// interface-body: '{' interface-member-declarations-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_interface_member_declarations_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_body_1:
					// emit syntax tree node associated with production
					// interface-body: '{' interface-member-declarations-optional '}'

					s += "lcb";
					s += ' ';
					s += m_interface_member_declarations_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_body.production_kind kind = (interface_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_body.production_kind.g_interface_body_1:
					// traverse syntax tree node associated with production
					// interface-body: '{' interface-member-declarations-optional '}'

						m_lcb.Visit (visitor, appData);
						m_interface_member_declarations_optional.Visit (visitor, appData);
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
			m_interface_member_declarations_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-body
		//

		public void _init ()
		{
			m_lcb = null;
			m_interface_member_declarations_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-body

		// counter of all nodes associated with syntax rule interface-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-body
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_interface_member_declarations_optional")] public interface_member_declarations_optional m_interface_member_declarations_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-body

		// delegate function (callback) prototype associated with syntax rule interface-body
		public delegate bool interface_body_Callback (SyntaxTreeCallbackReason reason, interface_body.production_kind kind, interface_body p_interface_body);

		// event associated with syntax rule interface-body
		public event interface_body_Callback interface_body_Event;

		// event trigger associated with syntax rule interface-body
		public bool Raise_interface_body_Event (SyntaxTreeCallbackReason reason, interface_body.production_kind kind, interface_body p_interface_body)
		{
			bool? status = interface_body_Event?.Invoke (reason, kind, p_interface_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-body
		//
		// traverse syntax tree node associated with any production of syntax rule interface-body
		//

		public void Traverse (interface_body p_interface_body)
		{
			if (p_interface_body.isLocked())
				return;
			p_interface_body.dolock();
			interface_body.production_kind kind = (interface_body.production_kind) p_interface_body.kind;
			p_interface_body.turn_reset ();
			if (Raise_interface_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_body))
			switch (kind)
			{
				case interface_body.production_kind.g_interface_body_1:
					// traverse syntax tree node associated with production
					// interface-body: '{' interface-member-declarations-optional '}'

					if (Raise_interface_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_body))
						Traverse (p_interface_body.m_interface_member_declarations_optional);
					p_interface_body.turn_inc ();
					Raise_interface_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_body);
				break;
			}
			Raise_interface_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_body);
			p_interface_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-body
		//

		public void TraverseCommon (interface_body p_interface_body)
		{
			interface_body.production_kind kind = (interface_body.production_kind) p_interface_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_body))
			switch (kind)
			{
				case interface_body.production_kind.g_interface_body_1:
					// traverse syntax tree node associated with production
					// interface-body: '{' interface-member-declarations-optional '}'

						TraverseCommon (p_interface_body.m_lcb);
						TraverseCommon (p_interface_body.m_interface_member_declarations_optional);
						TraverseCommon (p_interface_body.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-body

		//
		// create syntax tree node associated with production
		// interface-body: '{' interface-member-declarations-optional '}'

		//

		public interface_body interface_body_1 (SyntaxTreeToken p_token, interface_member_declarations_optional p_interface_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			interface_body p_interface_body_ref = new interface_body(p_token, p_interface_member_declarations_optional, p_token_1);
			p_token.parent = p_interface_body_ref;
			p_interface_member_declarations_optional.parent = p_interface_body_ref;
			p_token_1.parent = p_interface_body_ref;
			Raise_interface_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_body.production_kind.g_interface_body_1, p_interface_body_ref);
			return p_interface_body_ref;
		}
		#endregion
	};
}
