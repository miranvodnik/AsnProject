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
	// class associated with syntax rule extern-optional
	//

	[DataContract]
	public class	extern_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule extern-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule extern-optional
		{
			g_extern_optional_1 = 1,	// %empty

			g_extern_optional_2 = 2,	// extern

		};
		#endregion
		#region production markers associated with the syntax rule extern-optional

		// markers associated with production: extern-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: extern-optional -> extern

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule extern-optional

		// Constructor declaration(s) associated with production(s) of syntax rule extern-optional

		//
		// Constructor associated with the following production(s)
		// extern-optional -> %empty

		//

		public extern_optional () : base ((uint) ProductionID._extern_optional_ID, (uint) production_kind.g_extern_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// extern-optional -> extern

		//

		public extern_optional (SyntaxTreeToken p_token) : base ((uint) ProductionID._extern_optional_ID, (uint) production_kind.g_extern_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_extern = p_token;
		}

		// Copy constructor

		public extern_optional (extern_optional p_extern_optional) : base (p_extern_optional.id, p_extern_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_extern_optional.appInfo;
			switch ((production_kind) p_extern_optional.kind)
			{
				case production_kind.g_extern_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_extern_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_extern = (p_extern_optional.m_extern != null) ? new SyntaxTreeToken (p_extern_optional.m_extern) : null) != null) m_extern.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "extern_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new extern_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_extern?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule extern-optional

		// Content changing function(s) associated with production(s) of syntax rule extern-optional

		//
		// Content changing function associated with following production(s)
		// extern-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_extern_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// extern-optional -> extern

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_extern_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_extern = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule extern-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_extern != null) && m_extern.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule extern-optional

		//
		// emit production tree node associated with any production of syntax rule extern-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_extern_optional_1:
					// emit syntax tree node associated with production
					// extern-optional: %empty

				break;
				case production_kind.g_extern_optional_2:
					// emit syntax tree node associated with production
					// extern-optional: extern

					s += m_extern.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule extern-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "extern_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_extern_optional_1:
					// emit syntax tree node associated with production
					// extern-optional: %empty

				break;
				case production_kind.g_extern_optional_2:
					// emit syntax tree node associated with production
					// extern-optional: extern

					s += "extern";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule extern-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule extern-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			extern_optional.production_kind kind = (extern_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case extern_optional.production_kind.g_extern_optional_1:
					// traverse syntax tree node associated with production
					// extern-optional: %empty

				break;
				case extern_optional.production_kind.g_extern_optional_2:
					// traverse syntax tree node associated with production
					// extern-optional: extern

						m_extern.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_extern?.reparent (this);
		}

		//
		// initialize object associated with syntax rule extern-optional
		//

		public void _init ()
		{
			m_extern = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule extern-optional

		// counter of all nodes associated with syntax rule extern-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule extern-optional
		[DataMember (Name = "m_extern")] public SyntaxTreeToken m_extern { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule extern-optional

		// delegate function (callback) prototype associated with syntax rule extern-optional
		public delegate bool extern_optional_Callback (SyntaxTreeCallbackReason reason, extern_optional.production_kind kind, extern_optional p_extern_optional);

		// event associated with syntax rule extern-optional
		public event extern_optional_Callback extern_optional_Event;

		// event trigger associated with syntax rule extern-optional
		public bool Raise_extern_optional_Event (SyntaxTreeCallbackReason reason, extern_optional.production_kind kind, extern_optional p_extern_optional)
		{
			bool? status = extern_optional_Event?.Invoke (reason, kind, p_extern_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule extern-optional
		//
		// traverse syntax tree node associated with any production of syntax rule extern-optional
		//

		public void Traverse (extern_optional p_extern_optional)
		{
			if (p_extern_optional.isLocked())
				return;
			p_extern_optional.dolock();
			extern_optional.production_kind kind = (extern_optional.production_kind) p_extern_optional.kind;
			p_extern_optional.turn_reset ();
			if (Raise_extern_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_extern_optional))
			switch (kind)
			{
				case extern_optional.production_kind.g_extern_optional_1:
					// traverse syntax tree node associated with production
					// extern-optional: %empty

				break;
				case extern_optional.production_kind.g_extern_optional_2:
					// traverse syntax tree node associated with production
					// extern-optional: extern

				break;
			}
			Raise_extern_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_extern_optional);
			p_extern_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule extern-optional
		//

		public void TraverseCommon (extern_optional p_extern_optional)
		{
			extern_optional.production_kind kind = (extern_optional.production_kind) p_extern_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_extern_optional))
			switch (kind)
			{
				case extern_optional.production_kind.g_extern_optional_1:
					// traverse syntax tree node associated with production
					// extern-optional: %empty

				break;
				case extern_optional.production_kind.g_extern_optional_2:
					// traverse syntax tree node associated with production
					// extern-optional: extern

						TraverseCommon (p_extern_optional.m_extern);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_extern_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule extern-optional

		//
		// create syntax tree node associated with production
		// extern-optional: %empty

		//

		public extern_optional extern_optional_1 ()
		{
			extern_optional p_extern_optional_ref = new extern_optional();
			Raise_extern_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, extern_optional.production_kind.g_extern_optional_1, p_extern_optional_ref);
			return p_extern_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// extern-optional: extern

		//

		public extern_optional extern_optional_2 (SyntaxTreeToken p_token)
		{
			extern_optional p_extern_optional_ref = new extern_optional(p_token);
			p_token.parent = p_extern_optional_ref;
			Raise_extern_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, extern_optional.production_kind.g_extern_optional_2, p_extern_optional_ref);
			return p_extern_optional_ref;
		}
		#endregion
	};
}
