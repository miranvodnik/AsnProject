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
	// class associated with syntax rule query-continuation
	//

	[DataContract]
	public class	query_continuation : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule query-continuation
		public enum production_kind : ushort	// enumerated production(s) of syntax rule query-continuation
		{
			g_query_continuation_1 = 1,	// into identifier query-body

		};
		#endregion
		#region production markers associated with the syntax rule query-continuation

		// markers associated with production: query-continuation -> into identifier query-body

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_query_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule query-continuation

		// Constructor declaration(s) associated with production(s) of syntax rule query-continuation

		//
		// Constructor associated with the following production(s)
		// query-continuation -> into identifier query-body

		//

		public query_continuation (SyntaxTreeToken p_token, identifier p_identifier, query_body p_query_body) : base ((uint) ProductionID._query_continuation_ID, (uint) production_kind.g_query_continuation_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_into = p_token;
			children[1] = m_identifier = p_identifier;
			children[2] = m_query_body = p_query_body;
		}

		public query_continuation () { }

		// Copy constructor

		public query_continuation (query_continuation p_query_continuation) : base (p_query_continuation.id, p_query_continuation.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_query_continuation.appInfo;
			switch ((production_kind) p_query_continuation.kind)
			{
				case production_kind.g_query_continuation_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_into = (p_query_continuation.m_into != null) ? new SyntaxTreeToken (p_query_continuation.m_into) : null) != null) m_into.parent = this;
					if ((children [1] = m_identifier = (p_query_continuation.m_identifier != null) ? new identifier (p_query_continuation.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [2] = m_query_body = (p_query_continuation.m_query_body != null) ? new query_body (p_query_continuation.m_query_body) : null) != null) m_query_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "query_continuation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new query_continuation (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_into?.Dispose ();
			m_identifier?.Dispose ();
			m_query_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule query-continuation

		// Content changing function(s) associated with production(s) of syntax rule query-continuation

		//
		// Content changing function associated with following production(s)
		// query-continuation -> into identifier query-body

		//

		public void change(SyntaxTreeToken p_token, identifier p_identifier, query_body p_query_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_continuation_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_into = p_token;
			children [1] = m_identifier = p_identifier;
			children [2] = m_query_body = p_query_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule query-continuation
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_into != null) && m_into.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_query_body != null) && m_query_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule query-continuation

		//
		// emit production tree node associated with any production of syntax rule query-continuation
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_query_continuation_1:
					// emit syntax tree node associated with production
					// query-continuation: into identifier query-body

					s += m_into.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_query_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule query-continuation
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "query_continuation (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_query_continuation_1:
					// emit syntax tree node associated with production
					// query-continuation: into identifier query-body

					s += "into";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_query_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule query-continuation

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule query-continuation with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			query_continuation.production_kind kind = (query_continuation.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case query_continuation.production_kind.g_query_continuation_1:
					// traverse syntax tree node associated with production
					// query-continuation: into identifier query-body

						m_into.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_query_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_into?.reparent (this);
			m_identifier?.reparent (this);
			m_query_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule query-continuation
		//

		public void _init ()
		{
			m_into = null;
			m_identifier = null;
			m_query_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule query-continuation

		// counter of all nodes associated with syntax rule query-continuation
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule query-continuation
		[DataMember (Name = "m_into")] public SyntaxTreeToken m_into { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_query_body")] public query_body m_query_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule query-continuation

		// delegate function (callback) prototype associated with syntax rule query-continuation
		public delegate bool query_continuation_Callback (SyntaxTreeCallbackReason reason, query_continuation.production_kind kind, query_continuation p_query_continuation);

		// event associated with syntax rule query-continuation
		public event query_continuation_Callback query_continuation_Event;

		// event trigger associated with syntax rule query-continuation
		public bool Raise_query_continuation_Event (SyntaxTreeCallbackReason reason, query_continuation.production_kind kind, query_continuation p_query_continuation)
		{
			bool? status = query_continuation_Event?.Invoke (reason, kind, p_query_continuation);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule query-continuation
		//
		// traverse syntax tree node associated with any production of syntax rule query-continuation
		//

		public void Traverse (query_continuation p_query_continuation)
		{
			if (p_query_continuation.isLocked())
				return;
			p_query_continuation.dolock();
			query_continuation.production_kind kind = (query_continuation.production_kind) p_query_continuation.kind;
			p_query_continuation.turn_reset ();
			if (Raise_query_continuation_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_query_continuation))
			switch (kind)
			{
				case query_continuation.production_kind.g_query_continuation_1:
					// traverse syntax tree node associated with production
					// query-continuation: into identifier query-body

					if (Raise_query_continuation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_continuation))
						Traverse (p_query_continuation.m_identifier);
					p_query_continuation.turn_inc ();
					if (Raise_query_continuation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_continuation))
						Traverse (p_query_continuation.m_query_body);
					p_query_continuation.turn_inc ();
					Raise_query_continuation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_continuation);
				break;
			}
			Raise_query_continuation_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_query_continuation);
			p_query_continuation.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule query-continuation
		//

		public void TraverseCommon (query_continuation p_query_continuation)
		{
			query_continuation.production_kind kind = (query_continuation.production_kind) p_query_continuation.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_query_continuation))
			switch (kind)
			{
				case query_continuation.production_kind.g_query_continuation_1:
					// traverse syntax tree node associated with production
					// query-continuation: into identifier query-body

						TraverseCommon (p_query_continuation.m_into);
						TraverseCommon (p_query_continuation.m_identifier);
						TraverseCommon (p_query_continuation.m_query_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_query_continuation);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule query-continuation

		//
		// create syntax tree node associated with production
		// query-continuation: into identifier query-body

		//

		public query_continuation query_continuation_1 (SyntaxTreeToken p_token, identifier p_identifier, query_body p_query_body)
		{
			query_continuation p_query_continuation_ref = new query_continuation(p_token, p_identifier, p_query_body);
			p_token.parent = p_query_continuation_ref;
			p_identifier.parent = p_query_continuation_ref;
			p_query_body.parent = p_query_continuation_ref;
			Raise_query_continuation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_continuation.production_kind.g_query_continuation_1, p_query_continuation_ref);
			return p_query_continuation_ref;
		}
		#endregion
	};
}
