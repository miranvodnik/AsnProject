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
	// class associated with syntax rule Interpolated-Verbatim-String-End
	//

	[DataContract]
	public class	Interpolated_Verbatim_String_End : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Interpolated-Verbatim-String-End
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Interpolated-Verbatim-String-End
		{
			g_Interpolated_Verbatim_String_End_1 = 1,	// '"'

		};
		#endregion
		#region production markers associated with the syntax rule Interpolated-Verbatim-String-End

		// markers associated with production: Interpolated-Verbatim-String-End -> '"'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Interpolated-Verbatim-String-End

		// Constructor declaration(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-End

		//
		// Constructor associated with the following production(s)
		// Interpolated-Verbatim-String-End -> '"'

		//

		public Interpolated_Verbatim_String_End (SyntaxTreeToken p_token) : base ((uint) ProductionID._Interpolated_Verbatim_String_End_ID, (uint) production_kind.g_Interpolated_Verbatim_String_End_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_ise = p_token;
		}

		public Interpolated_Verbatim_String_End () { }

		// Copy constructor

		public Interpolated_Verbatim_String_End (Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End) : base (p_Interpolated_Verbatim_String_End.id, p_Interpolated_Verbatim_String_End.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Interpolated_Verbatim_String_End.appInfo;
			switch ((production_kind) p_Interpolated_Verbatim_String_End.kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_End_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ise = (p_Interpolated_Verbatim_String_End.m_ise != null) ? new SyntaxTreeToken (p_Interpolated_Verbatim_String_End.m_ise) : null) != null) m_ise.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Interpolated_Verbatim_String_End" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Interpolated_Verbatim_String_End (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ise?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Interpolated-Verbatim-String-End

		// Content changing function(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-End

		//
		// Content changing function associated with following production(s)
		// Interpolated-Verbatim-String-End -> '"'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Verbatim_String_End_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_ise = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Interpolated-Verbatim-String-End
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ise != null) && m_ise.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Interpolated-Verbatim-String-End

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-End
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_End_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-End: '"'

					s += m_ise.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-End
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Interpolated_Verbatim_String_End (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Interpolated_Verbatim_String_End_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-End: '"'

					s += "ise";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Interpolated-Verbatim-String-End

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-End with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Interpolated_Verbatim_String_End.production_kind kind = (Interpolated_Verbatim_String_End.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Interpolated_Verbatim_String_End.production_kind.g_Interpolated_Verbatim_String_End_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-End: '"'

						m_ise.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ise?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Interpolated-Verbatim-String-End
		//

		public void _init ()
		{
			m_ise = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Interpolated-Verbatim-String-End

		// counter of all nodes associated with syntax rule Interpolated-Verbatim-String-End
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Interpolated-Verbatim-String-End
		[DataMember (Name = "m_ise")] public SyntaxTreeToken m_ise { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Interpolated-Verbatim-String-End

		// delegate function (callback) prototype associated with syntax rule Interpolated-Verbatim-String-End
		public delegate bool Interpolated_Verbatim_String_End_Callback (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_End.production_kind kind, Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End);

		// event associated with syntax rule Interpolated-Verbatim-String-End
		public event Interpolated_Verbatim_String_End_Callback Interpolated_Verbatim_String_End_Event;

		// event trigger associated with syntax rule Interpolated-Verbatim-String-End
		public bool Raise_Interpolated_Verbatim_String_End_Event (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_End.production_kind kind, Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End)
		{
			bool? status = Interpolated_Verbatim_String_End_Event?.Invoke (reason, kind, p_Interpolated_Verbatim_String_End);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Interpolated-Verbatim-String-End
		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-End
		//

		public void Traverse (Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End)
		{
			if (p_Interpolated_Verbatim_String_End.isLocked())
				return;
			p_Interpolated_Verbatim_String_End.dolock();
			Interpolated_Verbatim_String_End.production_kind kind = (Interpolated_Verbatim_String_End.production_kind) p_Interpolated_Verbatim_String_End.kind;
			p_Interpolated_Verbatim_String_End.turn_reset ();
			if (Raise_Interpolated_Verbatim_String_End_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Interpolated_Verbatim_String_End))
			switch (kind)
			{
				case Interpolated_Verbatim_String_End.production_kind.g_Interpolated_Verbatim_String_End_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-End: '"'

				break;
			}
			Raise_Interpolated_Verbatim_String_End_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Interpolated_Verbatim_String_End);
			p_Interpolated_Verbatim_String_End.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-End
		//

		public void TraverseCommon (Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End)
		{
			Interpolated_Verbatim_String_End.production_kind kind = (Interpolated_Verbatim_String_End.production_kind) p_Interpolated_Verbatim_String_End.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_End))
			switch (kind)
			{
				case Interpolated_Verbatim_String_End.production_kind.g_Interpolated_Verbatim_String_End_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-End: '"'

						TraverseCommon (p_Interpolated_Verbatim_String_End.m_ise);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_End);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Interpolated-Verbatim-String-End

		//
		// create syntax tree node associated with production
		// Interpolated-Verbatim-String-End: '"'

		//

		public Interpolated_Verbatim_String_End Interpolated_Verbatim_String_End_1 (SyntaxTreeToken p_token)
		{
			Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End_ref = new Interpolated_Verbatim_String_End(p_token);
			p_token.parent = p_Interpolated_Verbatim_String_End_ref;
			Raise_Interpolated_Verbatim_String_End_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Verbatim_String_End.production_kind.g_Interpolated_Verbatim_String_End_1, p_Interpolated_Verbatim_String_End_ref);
			return p_Interpolated_Verbatim_String_End_ref;
		}
		#endregion
	};
}
