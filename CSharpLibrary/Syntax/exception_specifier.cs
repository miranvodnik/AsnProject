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
	// class associated with syntax rule exception-specifier
	//

	[DataContract]
	public class	exception_specifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule exception-specifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule exception-specifier
		{
			g_exception_specifier_1 = 1,	// '(' type identifier-optional ')'

		};
		#endregion
		#region production markers associated with the syntax rule exception-specifier

		// markers associated with production: exception-specifier -> '(' type identifier-optional ')'

		public enum production_marker_1 : ushort
		{
			m_type,
			m_identifier_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule exception-specifier

		// Constructor declaration(s) associated with production(s) of syntax rule exception-specifier

		//
		// Constructor associated with the following production(s)
		// exception-specifier -> '(' type identifier-optional ')'

		//

		public exception_specifier (SyntaxTreeToken p_token, type p_type, identifier_optional p_identifier_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._exception_specifier_ID, (uint) production_kind.g_exception_specifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_lrb = p_token;
			children[1] = m_type = p_type;
			children[2] = m_identifier_optional = p_identifier_optional;
			children[3] = m_rrb = p_token_1;
		}

		public exception_specifier () { }

		// Copy constructor

		public exception_specifier (exception_specifier p_exception_specifier) : base (p_exception_specifier.id, p_exception_specifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_exception_specifier.appInfo;
			switch ((production_kind) p_exception_specifier.kind)
			{
				case production_kind.g_exception_specifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_lrb = (p_exception_specifier.m_lrb != null) ? new SyntaxTreeToken (p_exception_specifier.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_type = (p_exception_specifier.m_type != null) ? new type (p_exception_specifier.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_identifier_optional = (p_exception_specifier.m_identifier_optional != null) ? new identifier_optional (p_exception_specifier.m_identifier_optional) : null) != null) m_identifier_optional.parent = this;
					if ((children [3] = m_rrb = (p_exception_specifier.m_rrb != null) ? new SyntaxTreeToken (p_exception_specifier.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "exception_specifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new exception_specifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_type?.Dispose ();
			m_identifier_optional?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule exception-specifier

		// Content changing function(s) associated with production(s) of syntax rule exception-specifier

		//
		// Content changing function associated with following production(s)
		// exception-specifier -> '(' type identifier-optional ')'

		//

		public void change(SyntaxTreeToken p_token, type p_type, identifier_optional p_identifier_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_exception_specifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_lrb = p_token;
			children [1] = m_type = p_type;
			children [2] = m_identifier_optional = p_identifier_optional;
			children [3] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule exception-specifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_identifier_optional != null) && m_identifier_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule exception-specifier

		//
		// emit production tree node associated with any production of syntax rule exception-specifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_exception_specifier_1:
					// emit syntax tree node associated with production
					// exception-specifier: '(' type identifier-optional ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_identifier_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule exception-specifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "exception_specifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_exception_specifier_1:
					// emit syntax tree node associated with production
					// exception-specifier: '(' type identifier-optional ')'

					s += "lrb";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule exception-specifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule exception-specifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			exception_specifier.production_kind kind = (exception_specifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case exception_specifier.production_kind.g_exception_specifier_1:
					// traverse syntax tree node associated with production
					// exception-specifier: '(' type identifier-optional ')'

						m_lrb.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_identifier_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_type?.reparent (this);
			m_identifier_optional?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule exception-specifier
		//

		public void _init ()
		{
			m_lrb = null;
			m_type = null;
			m_identifier_optional = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule exception-specifier

		// counter of all nodes associated with syntax rule exception-specifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule exception-specifier
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_identifier_optional")] public identifier_optional m_identifier_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule exception-specifier

		// delegate function (callback) prototype associated with syntax rule exception-specifier
		public delegate bool exception_specifier_Callback (SyntaxTreeCallbackReason reason, exception_specifier.production_kind kind, exception_specifier p_exception_specifier);

		// event associated with syntax rule exception-specifier
		public event exception_specifier_Callback exception_specifier_Event;

		// event trigger associated with syntax rule exception-specifier
		public bool Raise_exception_specifier_Event (SyntaxTreeCallbackReason reason, exception_specifier.production_kind kind, exception_specifier p_exception_specifier)
		{
			bool? status = exception_specifier_Event?.Invoke (reason, kind, p_exception_specifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule exception-specifier
		//
		// traverse syntax tree node associated with any production of syntax rule exception-specifier
		//

		public void Traverse (exception_specifier p_exception_specifier)
		{
			if (p_exception_specifier.isLocked())
				return;
			p_exception_specifier.dolock();
			exception_specifier.production_kind kind = (exception_specifier.production_kind) p_exception_specifier.kind;
			p_exception_specifier.turn_reset ();
			if (Raise_exception_specifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_exception_specifier))
			switch (kind)
			{
				case exception_specifier.production_kind.g_exception_specifier_1:
					// traverse syntax tree node associated with production
					// exception-specifier: '(' type identifier-optional ')'

					if (Raise_exception_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_exception_specifier))
						Traverse (p_exception_specifier.m_type);
					p_exception_specifier.turn_inc ();
					if (Raise_exception_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_exception_specifier))
						Traverse (p_exception_specifier.m_identifier_optional);
					p_exception_specifier.turn_inc ();
					Raise_exception_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_exception_specifier);
				break;
			}
			Raise_exception_specifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_exception_specifier);
			p_exception_specifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule exception-specifier
		//

		public void TraverseCommon (exception_specifier p_exception_specifier)
		{
			exception_specifier.production_kind kind = (exception_specifier.production_kind) p_exception_specifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_exception_specifier))
			switch (kind)
			{
				case exception_specifier.production_kind.g_exception_specifier_1:
					// traverse syntax tree node associated with production
					// exception-specifier: '(' type identifier-optional ')'

						TraverseCommon (p_exception_specifier.m_lrb);
						TraverseCommon (p_exception_specifier.m_type);
						TraverseCommon (p_exception_specifier.m_identifier_optional);
						TraverseCommon (p_exception_specifier.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_exception_specifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule exception-specifier

		//
		// create syntax tree node associated with production
		// exception-specifier: '(' type identifier-optional ')'

		//

		public exception_specifier exception_specifier_1 (SyntaxTreeToken p_token, type p_type, identifier_optional p_identifier_optional, SyntaxTreeToken p_token_1)
		{
			exception_specifier p_exception_specifier_ref = new exception_specifier(p_token, p_type, p_identifier_optional, p_token_1);
			p_token.parent = p_exception_specifier_ref;
			p_type.parent = p_exception_specifier_ref;
			p_identifier_optional.parent = p_exception_specifier_ref;
			p_token_1.parent = p_exception_specifier_ref;
			Raise_exception_specifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, exception_specifier.production_kind.g_exception_specifier_1, p_exception_specifier_ref);
			return p_exception_specifier_ref;
		}
		#endregion
	};
}
