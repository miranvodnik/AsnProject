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
	// class associated with syntax rule Verbatim-Interpolation-Format-optional
	//

	[DataContract]
	public class	Verbatim_Interpolation_Format_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Verbatim-Interpolation-Format-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Verbatim-Interpolation-Format-optional
		{
			g_Verbatim_Interpolation_Format_optional_1 = 1,	// %empty

			g_Verbatim_Interpolation_Format_optional_2 = 2,	// Verbatim-Interpolation-Format

		};
		#endregion
		#region production markers associated with the syntax rule Verbatim-Interpolation-Format-optional

		// markers associated with production: Verbatim-Interpolation-Format-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: Verbatim-Interpolation-Format-optional -> Verbatim-Interpolation-Format

		public enum production_marker_2 : ushort
		{
			m_Verbatim_Interpolation_Format,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Verbatim-Interpolation-Format-optional

		// Constructor declaration(s) associated with production(s) of syntax rule Verbatim-Interpolation-Format-optional

		//
		// Constructor associated with the following production(s)
		// Verbatim-Interpolation-Format-optional -> %empty

		//

		public Verbatim_Interpolation_Format_optional () : base ((uint) ProductionID._Verbatim_Interpolation_Format_optional_ID, (uint) production_kind.g_Verbatim_Interpolation_Format_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// Verbatim-Interpolation-Format-optional -> Verbatim-Interpolation-Format

		//

		public Verbatim_Interpolation_Format_optional (Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format) : base ((uint) ProductionID._Verbatim_Interpolation_Format_optional_ID, (uint) production_kind.g_Verbatim_Interpolation_Format_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_Verbatim_Interpolation_Format = p_Verbatim_Interpolation_Format;
		}

		// Copy constructor

		public Verbatim_Interpolation_Format_optional (Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional) : base (p_Verbatim_Interpolation_Format_optional.id, p_Verbatim_Interpolation_Format_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Verbatim_Interpolation_Format_optional.appInfo;
			switch ((production_kind) p_Verbatim_Interpolation_Format_optional.kind)
			{
				case production_kind.g_Verbatim_Interpolation_Format_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_Verbatim_Interpolation_Format_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_Verbatim_Interpolation_Format = (p_Verbatim_Interpolation_Format_optional.m_Verbatim_Interpolation_Format != null) ? new Verbatim_Interpolation_Format (p_Verbatim_Interpolation_Format_optional.m_Verbatim_Interpolation_Format) : null) != null) m_Verbatim_Interpolation_Format.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Verbatim_Interpolation_Format_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Verbatim_Interpolation_Format_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_Verbatim_Interpolation_Format?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Verbatim-Interpolation-Format-optional

		// Content changing function(s) associated with production(s) of syntax rule Verbatim-Interpolation-Format-optional

		//
		// Content changing function associated with following production(s)
		// Verbatim-Interpolation-Format-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_Verbatim_Interpolation_Format_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// Verbatim-Interpolation-Format-optional -> Verbatim-Interpolation-Format

		//

		public void change(Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format)
		{
			_init ();
			this.kind = (uint) production_kind.g_Verbatim_Interpolation_Format_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_Verbatim_Interpolation_Format = p_Verbatim_Interpolation_Format;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Verbatim-Interpolation-Format-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_Verbatim_Interpolation_Format != null) && m_Verbatim_Interpolation_Format.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Verbatim-Interpolation-Format-optional

		//
		// emit production tree node associated with any production of syntax rule Verbatim-Interpolation-Format-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Verbatim_Interpolation_Format_optional_1:
					// emit syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: %empty

				break;
				case production_kind.g_Verbatim_Interpolation_Format_optional_2:
					// emit syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: Verbatim-Interpolation-Format

					s += m_Verbatim_Interpolation_Format.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Verbatim-Interpolation-Format-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Verbatim_Interpolation_Format_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Verbatim_Interpolation_Format_optional_1:
					// emit syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: %empty

				break;
				case production_kind.g_Verbatim_Interpolation_Format_optional_2:
					// emit syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: Verbatim-Interpolation-Format

					s += m_Verbatim_Interpolation_Format.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Verbatim-Interpolation-Format-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Verbatim-Interpolation-Format-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Verbatim_Interpolation_Format_optional.production_kind kind = (Verbatim_Interpolation_Format_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_1:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: %empty

				break;
				case Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_2:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: Verbatim-Interpolation-Format

						m_Verbatim_Interpolation_Format.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_Verbatim_Interpolation_Format?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Verbatim-Interpolation-Format-optional
		//

		public void _init ()
		{
			m_Verbatim_Interpolation_Format = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Verbatim-Interpolation-Format-optional

		// counter of all nodes associated with syntax rule Verbatim-Interpolation-Format-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Verbatim-Interpolation-Format-optional
		[DataMember (Name = "m_Verbatim_Interpolation_Format")] public Verbatim_Interpolation_Format m_Verbatim_Interpolation_Format { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Verbatim-Interpolation-Format-optional

		// delegate function (callback) prototype associated with syntax rule Verbatim-Interpolation-Format-optional
		public delegate bool Verbatim_Interpolation_Format_optional_Callback (SyntaxTreeCallbackReason reason, Verbatim_Interpolation_Format_optional.production_kind kind, Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional);

		// event associated with syntax rule Verbatim-Interpolation-Format-optional
		public event Verbatim_Interpolation_Format_optional_Callback Verbatim_Interpolation_Format_optional_Event;

		// event trigger associated with syntax rule Verbatim-Interpolation-Format-optional
		public bool Raise_Verbatim_Interpolation_Format_optional_Event (SyntaxTreeCallbackReason reason, Verbatim_Interpolation_Format_optional.production_kind kind, Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional)
		{
			bool? status = Verbatim_Interpolation_Format_optional_Event?.Invoke (reason, kind, p_Verbatim_Interpolation_Format_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Verbatim-Interpolation-Format-optional
		//
		// traverse syntax tree node associated with any production of syntax rule Verbatim-Interpolation-Format-optional
		//

		public void Traverse (Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional)
		{
			if (p_Verbatim_Interpolation_Format_optional.isLocked())
				return;
			p_Verbatim_Interpolation_Format_optional.dolock();
			Verbatim_Interpolation_Format_optional.production_kind kind = (Verbatim_Interpolation_Format_optional.production_kind) p_Verbatim_Interpolation_Format_optional.kind;
			p_Verbatim_Interpolation_Format_optional.turn_reset ();
			if (Raise_Verbatim_Interpolation_Format_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Verbatim_Interpolation_Format_optional))
			switch (kind)
			{
				case Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_1:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: %empty

				break;
				case Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_2:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: Verbatim-Interpolation-Format

					if (Raise_Verbatim_Interpolation_Format_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Verbatim_Interpolation_Format_optional))
						Traverse (p_Verbatim_Interpolation_Format_optional.m_Verbatim_Interpolation_Format);
					p_Verbatim_Interpolation_Format_optional.turn_inc ();
					Raise_Verbatim_Interpolation_Format_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Verbatim_Interpolation_Format_optional);
				break;
			}
			Raise_Verbatim_Interpolation_Format_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Verbatim_Interpolation_Format_optional);
			p_Verbatim_Interpolation_Format_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Verbatim-Interpolation-Format-optional
		//

		public void TraverseCommon (Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional)
		{
			Verbatim_Interpolation_Format_optional.production_kind kind = (Verbatim_Interpolation_Format_optional.production_kind) p_Verbatim_Interpolation_Format_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Verbatim_Interpolation_Format_optional))
			switch (kind)
			{
				case Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_1:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: %empty

				break;
				case Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_2:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format-optional: Verbatim-Interpolation-Format

						TraverseCommon (p_Verbatim_Interpolation_Format_optional.m_Verbatim_Interpolation_Format);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Verbatim_Interpolation_Format_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Verbatim-Interpolation-Format-optional

		//
		// create syntax tree node associated with production
		// Verbatim-Interpolation-Format-optional: %empty

		//

		public Verbatim_Interpolation_Format_optional Verbatim_Interpolation_Format_optional_1 ()
		{
			Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional_ref = new Verbatim_Interpolation_Format_optional();
			Raise_Verbatim_Interpolation_Format_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_1, p_Verbatim_Interpolation_Format_optional_ref);
			return p_Verbatim_Interpolation_Format_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// Verbatim-Interpolation-Format-optional: Verbatim-Interpolation-Format

		//

		public Verbatim_Interpolation_Format_optional Verbatim_Interpolation_Format_optional_2 (Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format)
		{
			Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional_ref = new Verbatim_Interpolation_Format_optional(p_Verbatim_Interpolation_Format);
			p_Verbatim_Interpolation_Format.parent = p_Verbatim_Interpolation_Format_optional_ref;
			Raise_Verbatim_Interpolation_Format_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Verbatim_Interpolation_Format_optional.production_kind.g_Verbatim_Interpolation_Format_optional_2, p_Verbatim_Interpolation_Format_optional_ref);
			return p_Verbatim_Interpolation_Format_optional_ref;
		}
		#endregion
	};
}
