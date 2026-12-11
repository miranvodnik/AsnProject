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
	// class associated with syntax rule identifier
	//

	[DataContract]
	public class	identifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule identifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule identifier
		{
			g_identifier_1 = 1,	// raw-identifier

		};
		#endregion
		#region production markers associated with the syntax rule identifier

		// markers associated with production: identifier -> raw-identifier

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule identifier

		// Constructor declaration(s) associated with production(s) of syntax rule identifier

		//
		// Constructor associated with the following production(s)
		// identifier -> raw-identifier

		//

		public identifier (SyntaxTreeToken p_token) : base ((uint) ProductionID._identifier_ID, (uint) production_kind.g_identifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_raw_identifier = p_token;
		}

		public identifier () { }

		// Copy constructor

		public identifier (identifier p_identifier) : base (p_identifier.id, p_identifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_identifier.appInfo;
			switch ((production_kind) p_identifier.kind)
			{
				case production_kind.g_identifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_raw_identifier = (p_identifier.m_raw_identifier != null) ? new SyntaxTreeToken (p_identifier.m_raw_identifier) : null) != null) m_raw_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "identifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new identifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_raw_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule identifier

		// Content changing function(s) associated with production(s) of syntax rule identifier

		//
		// Content changing function associated with following production(s)
		// identifier -> raw-identifier

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_identifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_raw_identifier = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule identifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_raw_identifier != null) && m_raw_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule identifier

		//
		// emit production tree node associated with any production of syntax rule identifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_identifier_1:
					// emit syntax tree node associated with production
					// identifier: raw-identifier

					s += m_raw_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule identifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "identifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_identifier_1:
					// emit syntax tree node associated with production
					// identifier: raw-identifier

					s += "raw_identifier";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule identifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule identifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			identifier.production_kind kind = (identifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case identifier.production_kind.g_identifier_1:
					// traverse syntax tree node associated with production
					// identifier: raw-identifier

						m_raw_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_raw_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule identifier
		//

		public void _init ()
		{
			m_raw_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule identifier

		// counter of all nodes associated with syntax rule identifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule identifier
		[DataMember (Name = "m_raw_identifier")] public SyntaxTreeToken m_raw_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule identifier

		// delegate function (callback) prototype associated with syntax rule identifier
		public delegate bool identifier_Callback (SyntaxTreeCallbackReason reason, identifier.production_kind kind, identifier p_identifier);

		// event associated with syntax rule identifier
		public event identifier_Callback identifier_Event;

		// event trigger associated with syntax rule identifier
		public bool Raise_identifier_Event (SyntaxTreeCallbackReason reason, identifier.production_kind kind, identifier p_identifier)
		{
			bool? status = identifier_Event?.Invoke (reason, kind, p_identifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule identifier
		//
		// traverse syntax tree node associated with any production of syntax rule identifier
		//

		public void Traverse (identifier p_identifier)
		{
			if (p_identifier.isLocked())
				return;
			p_identifier.dolock();
			identifier.production_kind kind = (identifier.production_kind) p_identifier.kind;
			p_identifier.turn_reset ();
			if (Raise_identifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_identifier))
			switch (kind)
			{
				case identifier.production_kind.g_identifier_1:
					// traverse syntax tree node associated with production
					// identifier: raw-identifier

				break;
			}
			Raise_identifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_identifier);
			p_identifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule identifier
		//

		public void TraverseCommon (identifier p_identifier)
		{
			identifier.production_kind kind = (identifier.production_kind) p_identifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_identifier))
			switch (kind)
			{
				case identifier.production_kind.g_identifier_1:
					// traverse syntax tree node associated with production
					// identifier: raw-identifier

						TraverseCommon (p_identifier.m_raw_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_identifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule identifier

		//
		// create syntax tree node associated with production
		// identifier: raw-identifier

		//

		public identifier identifier_1 (SyntaxTreeToken p_token)
		{
			identifier p_identifier_ref = new identifier(p_token);
			p_token.parent = p_identifier_ref;
			Raise_identifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, identifier.production_kind.g_identifier_1, p_identifier_ref);
			return p_identifier_ref;
		}
		#endregion
	};
}
