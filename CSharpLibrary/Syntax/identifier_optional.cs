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
	// class associated with syntax rule identifier-optional
	//

	[DataContract]
	public class	identifier_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule identifier-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule identifier-optional
		{
			g_identifier_optional_1 = 1,	// %empty

			g_identifier_optional_2 = 2,	// identifier

		};
		#endregion
		#region production markers associated with the syntax rule identifier-optional

		// markers associated with production: identifier-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: identifier-optional -> identifier

		public enum production_marker_2 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule identifier-optional

		// Constructor declaration(s) associated with production(s) of syntax rule identifier-optional

		//
		// Constructor associated with the following production(s)
		// identifier-optional -> %empty

		//

		public identifier_optional () : base ((uint) ProductionID._identifier_optional_ID, (uint) production_kind.g_identifier_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// identifier-optional -> identifier

		//

		public identifier_optional (identifier p_identifier) : base ((uint) ProductionID._identifier_optional_ID, (uint) production_kind.g_identifier_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		// Copy constructor

		public identifier_optional (identifier_optional p_identifier_optional) : base (p_identifier_optional.id, p_identifier_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_identifier_optional.appInfo;
			switch ((production_kind) p_identifier_optional.kind)
			{
				case production_kind.g_identifier_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_identifier_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_identifier_optional.m_identifier != null) ? new identifier (p_identifier_optional.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "identifier_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new identifier_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule identifier-optional

		// Content changing function(s) associated with production(s) of syntax rule identifier-optional

		//
		// Content changing function associated with following production(s)
		// identifier-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_identifier_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// identifier-optional -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_identifier_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule identifier-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule identifier-optional

		//
		// emit production tree node associated with any production of syntax rule identifier-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_identifier_optional_1:
					// emit syntax tree node associated with production
					// identifier-optional: %empty

				break;
				case production_kind.g_identifier_optional_2:
					// emit syntax tree node associated with production
					// identifier-optional: identifier

					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule identifier-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "identifier_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_identifier_optional_1:
					// emit syntax tree node associated with production
					// identifier-optional: %empty

				break;
				case production_kind.g_identifier_optional_2:
					// emit syntax tree node associated with production
					// identifier-optional: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule identifier-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule identifier-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			identifier_optional.production_kind kind = (identifier_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case identifier_optional.production_kind.g_identifier_optional_1:
					// traverse syntax tree node associated with production
					// identifier-optional: %empty

				break;
				case identifier_optional.production_kind.g_identifier_optional_2:
					// traverse syntax tree node associated with production
					// identifier-optional: identifier

						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule identifier-optional
		//

		public void _init ()
		{
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule identifier-optional

		// counter of all nodes associated with syntax rule identifier-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule identifier-optional
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule identifier-optional

		// delegate function (callback) prototype associated with syntax rule identifier-optional
		public delegate bool identifier_optional_Callback (SyntaxTreeCallbackReason reason, identifier_optional.production_kind kind, identifier_optional p_identifier_optional);

		// event associated with syntax rule identifier-optional
		public event identifier_optional_Callback identifier_optional_Event;

		// event trigger associated with syntax rule identifier-optional
		public bool Raise_identifier_optional_Event (SyntaxTreeCallbackReason reason, identifier_optional.production_kind kind, identifier_optional p_identifier_optional)
		{
			bool? status = identifier_optional_Event?.Invoke (reason, kind, p_identifier_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule identifier-optional
		//
		// traverse syntax tree node associated with any production of syntax rule identifier-optional
		//

		public void Traverse (identifier_optional p_identifier_optional)
		{
			if (p_identifier_optional.isLocked())
				return;
			p_identifier_optional.dolock();
			identifier_optional.production_kind kind = (identifier_optional.production_kind) p_identifier_optional.kind;
			p_identifier_optional.turn_reset ();
			if (Raise_identifier_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_identifier_optional))
			switch (kind)
			{
				case identifier_optional.production_kind.g_identifier_optional_1:
					// traverse syntax tree node associated with production
					// identifier-optional: %empty

				break;
				case identifier_optional.production_kind.g_identifier_optional_2:
					// traverse syntax tree node associated with production
					// identifier-optional: identifier

					if (Raise_identifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_identifier_optional))
						Traverse (p_identifier_optional.m_identifier);
					p_identifier_optional.turn_inc ();
					Raise_identifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_identifier_optional);
				break;
			}
			Raise_identifier_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_identifier_optional);
			p_identifier_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule identifier-optional
		//

		public void TraverseCommon (identifier_optional p_identifier_optional)
		{
			identifier_optional.production_kind kind = (identifier_optional.production_kind) p_identifier_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_identifier_optional))
			switch (kind)
			{
				case identifier_optional.production_kind.g_identifier_optional_1:
					// traverse syntax tree node associated with production
					// identifier-optional: %empty

				break;
				case identifier_optional.production_kind.g_identifier_optional_2:
					// traverse syntax tree node associated with production
					// identifier-optional: identifier

						TraverseCommon (p_identifier_optional.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_identifier_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule identifier-optional

		//
		// create syntax tree node associated with production
		// identifier-optional: %empty

		//

		public identifier_optional identifier_optional_1 ()
		{
			identifier_optional p_identifier_optional_ref = new identifier_optional();
			Raise_identifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, identifier_optional.production_kind.g_identifier_optional_1, p_identifier_optional_ref);
			return p_identifier_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// identifier-optional: identifier

		//

		public identifier_optional identifier_optional_2 (identifier p_identifier)
		{
			identifier_optional p_identifier_optional_ref = new identifier_optional(p_identifier);
			p_identifier.parent = p_identifier_optional_ref;
			Raise_identifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, identifier_optional.production_kind.g_identifier_optional_2, p_identifier_optional_ref);
			return p_identifier_optional_ref;
		}
		#endregion
	};
}
